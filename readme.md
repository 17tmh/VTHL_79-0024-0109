# Nested Messages

## Direction From Client To Vcon

### Access
Access: Zugriffsdaten (symmetrisch für *Request* und *Response* sowohl für *Object* als auch für *Bit*)
- ObjectAccess (1) **DONE** **Tested**
- BitAccess (2)    **DONE** **Tested**

Verwendet in:
- ObjectRequest **DONE** **Tested**
- BitRequest    **DONE** **Tested**

### SubscribeAccess
SubscribeAccess = Access + Period = Zugriffsdaten + Zugriffsperiode
- ObjectSubcribeAccess (3) **DONE** **Tested**
- BitSubscribeAccess (4)   **DONE** **Tested**

Verwendet in:
- ObjectSubscribeRequest **DONE** **Tested**
- BitSubscribeRequest    **DONE** **Tested**

### MeasurementAccess
MeasurementAccess = Access + Start + Duration + Period = Zugriffsdaten + Zugriffszeitoffset + Zugriffsdauer + Zugriffsperiode
- ObjectMeasurementAccess (5) **DONE** **Tested**
- BitMeasurementAccess (6)    **DONE** **Tested**
	
**Beide** verwendet in:
- MeasurementRequest **DONE** **Tested**

## Direction From Vcon To Client

### Data
Data: Access + Timestamp = Zugriffsdaten + Zeitstempel
- ObjectData (7) **DONE**
- BitData (8)    **DONE**
	
Verwendet in:
- ObjectResponse       **DONE** **Tested**
- BitResponse          **DONE** **Tested**
- MeasurementDataAsync **DONE** **Tested**

### DataPlusSubscriptionID
DataPlusSubscriptionID = Data + SubscriptionId = Access + Timestamp + SubscriptionId
- ObjectDataPlusSubscriptionID (9) **DONE** **Tested**
- BitDataPlusSubscriptionID (10)   **DONE** **Tested**

Verwendet in:
- SubscriptionDataAsync **DONE** **Tested**

# BitAccess

- *Toggle*, *Clear* und *Set* werden in dieser *Reihenfolge* ausgeführt!
- Folglich wird, wenn ein Bit für Set ausgewählt ist, dieses Bit auch **immer** den Wert 1 haben, weil Set als letzte Operation ausgeführt wird.
- *Read* enthält die Bit-Nummern, deren Wert nach Ausführung der Operationen gelesen werden sollen. Das Ergebnis dieser Leseoperation wir dann in *Read* geschrieben. Die Reihenfolge wir dabei eingehalten!

Beispiel:

Request: Read = [0, 10, 5]
 
Response: Read = [<Wert von Bit 0>, <Wert von Bit 10>, <Wert von Bit 5>] = [1, 0, 0] (Beispieldaten)

Während bei *Clear* und *Set* auf das Auslesen verzichtet werden kann, ist das bei *Toggle* nicht der Fall, wenn man prinzipiell am Bitwert interessiert ist.


