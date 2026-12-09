# Coffee Break API

API minimale in .NET 10 per la pausa caffè: espone il menu delle bevande e permette di ordinarne una indicando la quantità.
Gli ordini sono conservati solo in memoria (nessun database) e si perdono al riavvio.

## Avvio

```bash
dotnet run --project src/CoffeeBreak.Api
```

L'API ascolta su <http://localhost:5080>. Le richieste di esempio per l'editor sono in [`CoffeeBreak.Api.http`](CoffeeBreak.Api.http).

## Endpoint

### `GET /menu`

```bash
curl http://localhost:5080/menu
```

Risposta `200 OK`:

```json
[
  { "id": "espresso", "name": "Espresso", "price": 1.20 },
  { "id": "cappuccino", "name": "Cappuccino", "price": 1.80 },
  { "id": "decaffeinato", "name": "Decaffeinato", "price": 1.50 }
]
```

### `POST /orders`

Corpo: `drinkId` (obbligatorio, un `id` del menu) e `quantity` (opzionale, intero ≥ 1, default 1).

```bash
curl -i -X POST http://localhost:5080/orders \
  -H "Content-Type: application/json" \
  -d '{"drinkId":"espresso","quantity":2}'
```

Risposta `201 Created` (con header `Location`):

```json
{
  "id": "344ef4c8-b525-48f1-973b-b16d5c5d920f",
  "drinkId": "espresso",
  "drinkName": "Espresso",
  "quantity": 2,
  "total": 2.40,
  "createdAt": "2026-12-09T14:52:29.3795122+00:00"
}
```

Un `drinkId` sconosciuto (o una `quantity` inferiore a 1) risponde `400 Bad Request`:

```json
{ "error": "Bevanda sconosciuta: 'te'." }
```
