# real-time-request-handling

## Connect

Start the API with the https profile. The hub is:

`https://localhost:7171/hubs/devices`

Send the device secret in the `Authorization` header. Any of these forms works:

```text
DeviceKey <secret>
Bearer <secret>
Bearer DeviceKey <secret>
```

`Device-001` is the device name. The value to send is that device's `Key` in `src/Host/Configurations/outersystems.json`.

On the [SignalR Web Client](https://gourav-d.github.io/SignalR-Web-Client/dist/), use the Advance view:

- Hub address: `https://localhost:7171/hubs/devices`
- Authentication Header: the secret only. The page sends it as `Bearer` on HTTP and as `access_token` on the WebSocket.

Device-001 and Device-002 can connect. Device-003 is expired. Device-004 is inactive.

A .NET client can send the header directly:

```csharp
var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:7171/hubs/devices", options =>
    {
        options.Headers["Authorization"] = "DeviceKey " + secret;
    })
    .Build();

await connection.StartAsync();
```

The hub then sends `Registered` with the device id.

## Where the key is stored

Each device in `src/Host/Configurations/outersystems.json` has a `Key`. That is the exact value you send. For this POC it is stored and compared directly. There is no pepper and no hash.
