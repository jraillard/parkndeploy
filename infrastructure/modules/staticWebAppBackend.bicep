param backendLinkedResourceId string
param swaName string
param location string

resource staticWebAppBackend 'Microsoft.Web/staticSites/linkedBackends@2025-03-01' = {
  name: '${swaName}/backend'
  properties: {
    backendResourceId: backendLinkedResourceId
    region: location
  }
}
