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





