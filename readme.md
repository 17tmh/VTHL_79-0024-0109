### Access
Access: Zugriffsdaten (symmetrisch für *Request* und *Response* sowohl für *Object* als auch für *Bit*)
- ObjectAccess
- BitAccess

Verwendet in:
- ObjectRequest
- BitRequest

### SubscribeAccess
SubscribeAccess = Access + Period = Zugriffsdaten + Zugriffsperiode
- ObjectSubcribeAccess
- BitSubscribeAccess

Verwendet in:
- ObjectSubscribeRequest
- BitSubscribeRequest

### MeasurementAccess
MeasurementAccess = Access + Start + Duration + Perio = Zugriffsdaten + Zugriffszeitoffset + Zugriffsdauer + Zugriffsperiode
- ObjectMeasurementAccess
- BitMeasurementAccess
	
**Beide** verwendet in:
- MeasurementRequest

### Data
Data: Access + Timestamp = Zugriffsdaten + Zeitstempel
- ObjectData
- BitData
	
Verwendet in:
- ObjectResponse
- BitResponse
- MeasurementDataAsync

### DataPlusSubscriptionID
DataPlusSubscriptionID = Data + SubscriptionId = Access + Timestamp + SubscriptionId
- ObjectDataPlusSubscriptionID
- BitDataPlusSubscriptionID

Verwendet in:
- SubscriptionDataAsync




