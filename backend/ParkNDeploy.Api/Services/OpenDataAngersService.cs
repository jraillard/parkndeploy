using System.Globalization;
﻿using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace ParkNDeploy.Api.Services
{
    /// <summary>
    /// Service allowing to call OpenDataAngers API
    /// </summary>
    public class OpenDataAngersService
    {
        private readonly HttpClient _client;

        public OpenDataAngersService(HttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// Get Angers parkings
        /// </summary>
        /// <returns>List of parkings</returns>
        public async Task<Parking[]> GetParkingsAsync(string? parkingName)
        {
            // Compute URL to call depending on filters
            var parkingAngersDataSetUrl = "/api/explore/v2.1/catalog/datasets/parking-angers/records?order_by=nom&limit=100";
            var angersStationnementDataSetUrl = "/api/explore/v2.1/catalog/datasets/angers_stationnement/records?limit=100";
            if (!string.IsNullOrEmpty(parkingName))
            {
                parkingAngersDataSetUrl += $"&where=search(nom%2C%20%22{parkingName}%22)";
            }

            // Retrieve real-time parking data from parking-angers dataset
            var parkingAngersDataSetResponse = await _client
                .GetFromJsonAsync<ParkingAngersDataSetResponse?>(parkingAngersDataSetUrl);

            if (parkingAngersDataSetResponse is null)
                return [];

            // Retrive the parking details through angers-stationnement dataset
            var angersStationnementDataSetResponse = await _client
                .GetFromJsonAsync<AngersStationnementDataSetResponse?>(angersStationnementDataSetUrl);

            IEnumerable<Parking> parkingData;

            if (angersStationnementDataSetResponse is null)
            {
                // Use the basic data from parking-angers dataset
                parkingData = parkingAngersDataSetResponse.Parkings
                    .Select(x => new Parking(
                        x.Name,
                        x.AvailablePlaces,
                        string.Empty,
                        ParkingStatus.Undefined // Parking status cannot be determined
                    ))
                    .OrderByDescending(x => x.AvailablePlaces); // Order by available places cause status isnt defined
            }
            else
            {
                // Merge the data from both datasets : they share no identifier, so parkings are matched by name
                // (e.g. "Saint Laud 2" in parking-angers is "Parking St Laud II" in angers_stationnement)
                parkingData = parkingAngersDataSetResponse.Parkings
                    .Select(parkingAngers =>
                    {
                        var name = NormalizeName(parkingAngers.Name);
                        var angersStationnement = angersStationnementDataSetResponse.Parkings
                            .FirstOrDefault(x => NormalizeName(x.Name) == name)
                            ?? angersStationnementDataSetResponse.Parkings
                            .FirstOrDefault(x => NormalizeName(x.Name).EndsWith($" {name}"));

                        if (angersStationnement is null || angersStationnement.MaxPlaces <= 0)
                            return new Parking(parkingAngers.Name, parkingAngers.AvailablePlaces, string.Empty, ParkingStatus.Undefined);

                        return new Parking(
                            parkingAngers.Name,
                            parkingAngers.AvailablePlaces,
                            angersStationnement.Address,
                            ((double)parkingAngers.AvailablePlaces / angersStationnement.MaxPlaces) switch
                            {
                                // sub 10% = Red, sub 50% = Orange, 50%+ = Green
                                <= 0.10f => ParkingStatus.Red,
                                <= 0.50f => ParkingStatus.Orange,
                                _ => ParkingStatus.Green
                            }
                        );
                    })
                    .OrderByDescending(x => x.AvailablePlaces);
            }

            return parkingData.ToArray();
        }

        /// <summary>
        /// Normalize a parking name so that both datasets spellings can be compared
        /// </summary>
        private static string NormalizeName(string name)
        {
            var withoutAccents = new string(name
                .Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            var words = withoutAccents
                .ToLowerInvariant()
                .Replace('-', ' ')
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(word => word is not ("parking" or "du" or "le"))
                .Select(word => word switch { "st" => "saint", "ii" => "2", _ => word });

            return string.Join(' ', words);
        }
    }

    public record ParkingAngersDataSetResponse(
        [property: JsonPropertyName("total_count")] int TotalCount,
        [property: JsonPropertyName("results")] ParkingAngersDataSetResponseItem[] Parkings);

    public record ParkingAngersDataSetResponseItem(
        [property: JsonPropertyName("nom")] string Name,
        [property: JsonPropertyName("disponible")] int AvailablePlaces);

    public record AngersStationnementDataSetResponse(
        [property: JsonPropertyName("total_count")] int TotalCount,
        [property: JsonPropertyName("results")] AngersStationnementDataSetResponseItem[] Parkings);

    public record AngersStationnementDataSetResponseItem(
        [property: JsonPropertyName("nom")] string Name,
        [property: JsonPropertyName("adresse")] string Address,
        [property: JsonPropertyName("nb_places")] int MaxPlaces);

    public record Parking(
        string Name,
        int AvailablePlaces,
        string Address,
        ParkingStatus Status);

    public enum ParkingStatus
    {
        Undefined = 0,
        Green = 1,
        Orange = 2,
        Red = 3,
    }
}
