# Coffee Break API

API minimale in .NET 10 per la pausa caffè: espone il menu delle bevande e permette di ordinarle.
Gli ordini sono conservati solo in memoria (nessun database) e vanno persi al riavvio.

## Avvio

```bash
dotnet run --project src/CoffeeBreak.Api
```

L'applicazione ascolta su `http://localhost:5080`. Esempi pronti all'uso sono in
[`CoffeeBreak.Api.http`](CoffeeBreak.Api.http).

## Endpoint

### `GET /menu`

Restituisce l'elenco delle bevande (`espresso`, `cappuccino`, `decaffeinato`).

```bash
curl http://localhost:5080/menu
```

```json
[
  { "id": "espresso", "name": "Espresso", "price": 1.20 },
  { "id": "cappuccino", "name": "Cappuccino", "price": 1.80 },
  { "id": "decaffeinato", "name": "Decaffeinato", "price": 1.50 }
]
```

### `POST /orders`

Crea un ordine. `drinkId` è obbligatorio; `quantity` è facoltativa (default 1, minimo 1).

```bash
curl -i -X POST http://localhost:5080/orders \
  -H "Content-Type: application/json" \
  -d '{"drinkId": "cappuccino", "quantity": 2}'
```

Risposta `201 Created` (con header `Location`):

```json
{
  "id": "20d6c30e-099f-43fc-b9f3-2fce93752560",
  "drinkId": "cappuccino",
  "drinkName": "Cappuccino",
  "quantity": 2,
  "total": 3.60,
  "createdAt": "2026-12-07T11:30:32.798255+00:00"
}
```

Un `drinkId` sconosciuto (o una quantità inferiore a 1) risponde `400 Bad Request`:

```bash
curl -i -X POST http://localhost:5080/orders \
  -H "Content-Type: application/json" \
  -d '{"drinkId": "tè"}'
```

### `GET /orders/{id}`

Restituisce un ordine creato in precedenza (`200`) oppure `404` se non esiste.
