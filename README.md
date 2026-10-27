# real-time-request-handling

## Connect (SignalR)

Start the API with the https profile. The hub is:

`https://localhost:7171/hubs/devices`

Send the device secret in the `Authorization` header. Any of these forms works:

```text
DeviceKey <secret>
Bearer <secret>
Bearer DeviceKey <secret>
```

`Device-001` is the device name. The value to send is that device's `Key` from:

`src/Host/Configurations/outersystems.json` → `OuterSystemSeed` → `Systems` → `Devices` → `Key`

Example for Device-001:

```text
Yf+VChQsFG/SFx2Uif2rrANoHDmz4+zT3v+i4re0fEM=
```

On the [SignalR Web Client](https://gourav-d.github.io/SignalR-Web-Client/dist/), use the Advance view:

- Hub address: `https://localhost:7171/hubs/devices`
- Authentication Header: the secret only. The page sends it as `Bearer` on HTTP and as `access_token` on the WebSocket.
- Listen for hub methods: `Registered`, `WebhookRequest`

Device-001 and Device-002 can connect. Device-003 is expired. Device-004 is inactive.

A .NET client can send the header directly:

```csharp
var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:7171/hubs/devices", options =>
    {
        options.Headers["Authorization"] = "DeviceKey " + secret;
    })
    .Build();

connection.On<DeviceWebhookNotification>("WebhookRequest", payload => { /* handle */ });

await connection.StartAsync();
```

The hub then sends `Registered` with the device id. Pending webhooks for that device are flushed on connect.

## Webhook receive

`POST https://localhost:7171/api/webhook/receive`

Body (example for Device-001):

```json
{
  "externalRequestId": "22222222-2222-2222-2222-222222222201",
  "source": "demo",
  "customerName": "Ada",
  "amount": 10,
  "description": "test"
}
```

`externalRequestId` must match an Outer Systems device `Id` in `outersystems.json`.

Flow:

1. Validate device (active / credential / system).
2. Persist a `WebhookRequestLogs` row (`ToBeProcessed` or `WrongData`).
3. Enqueue delivery on the in-process work queue (POC stand-in for RabbitMQ).
4. Worker pushes `WebhookRequest` over SignalR if the device is online; otherwise status becomes `Processing` until the device connects.

## Where the key is stored

Path: `src/Host/Configurations/outersystems.json` → `OuterSystemSeed.Systems[].Devices[].Key`

That `Key` is the exact value you send in `Authorization` / `access_token`. For this POC it is stored and compared directly. There is no pepper and no hash.

## Work queue (POC)

`IWorkDispatcher` enqueues delivery work. The current implementation is an in-process `Channel` + hosted worker. Later this can be swapped for RabbitMQ without changing webhook/hub call sites.
