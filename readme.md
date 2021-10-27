# Nested Messages

## Direction From Client To Vcon

### Access
Access: Zugriffsdaten (symmetrisch für *Request* und *Response* sowohl für *Object* als auch für *Bit*)
- ObjectAccess
- BitAccess

Verwendet in:
- ObjectRequest
- BitRequest

### SubscribeAccess
SubscribeAccess = Access + Period = Zugriffsdaten + Zugriffsperiode
- ObjectSubcribeAccess (3)
- BitSubscribeAccess (4)

Verwendet in:
- ObjectSubscribeRequest
- BitSubscribeRequest

### MeasurementAccess
MeasurementAccess = Access + Start + Duration + Period = Zugriffsdaten + Zugriffszeitoffset + Zugriffsdauer + Zugriffsperiode
- ObjectMeasurementAccess (5)
- BitMeasurementAccess (6)
	
**Beide** verwendet in:
- MeasurementRequest

## Direction From Vcon To Client

### Data
Data: Access + Timestamp = Zugriffsdaten + Zeitstempel
- ObjectData (7)
- BitData (8)
	
Verwendet in:
- ObjectResponse
- BitResponse
- MeasurementDataAsync

### DataPlusSubscriptionID
DataPlusSubscriptionID = Data + SubscriptionId = Access + Timestamp + SubscriptionId
- ObjectDataPlusSubscriptionID (9)
- BitDataPlusSubscriptionID (10)

Verwendet in:
- SubscriptionDataAsync

















# Termin Montag
- Einschalten:
  - Connection string?
    - Username, Passwort: Hart kodiert, wird mitgeteilt
	- VHost wird bereit gestellt
	- Hostname: TRUMPF_MESSAGE_BUS_HMI_HOST (Windows Umgebungsvariable, Brandt kümmert sich drum)
- Ausschalten:
  - notwendig? (strg-c)
  
- Logging:
  - Bind Mount (langsam)
  - Docker Volume

- Dockerfile (PID1-Problem)

```
FROM mcr.microsoft.com/dotnet/aspnet:5.0
COPY bin/Release/net5.0/publish/ App/
WORKDIR /App
ENTRYPOINT ["dotnet", "Vcon.dll"]
```

- Docker Image import / export?


TRUMPF_MESSAGE_BUS_HMI_HOST

Dockerfile + Setup weiterleiten an Herr Hummel damit die drüber schauen können.













