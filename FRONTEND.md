# Frontend de este backend

El cliente web de Fonti **no vive en este repo**. Está en otro proyecto (Angular).

## Dónde está

| Desde | Ruta |
|-------|------|
| **WSL Ubuntu-22.04** | `/root/proyectos/robert/fonti/fonti-app` |
| **Windows (UNC)** | `\\wsl.localhost\Ubuntu-22.04\root\proyectos\robert\fonti\fonti-app` |

Repo / carpeta: `fonti-app`.  
Guía inversa (este backend visto desde el front): `BACKEND.md` dentro de ese proyecto.

## Cómo se habla con este API

El front lee `src/assets/config.local.json` (`environment.ts` → `configUrl`).

| Clave | Host local | Proyecto |
|-------|------------|----------|
| `auth` | `https://localhost:44390/api/v2/` (IIS) o `http://localhost:5000/api/v2/` | `cod.auth` |
| `data` | `https://localhost:44367/api/v2/` (IIS) o `http://localhost:5001/api/v2/` | `cod.data` |

La app Angular corre en **http://localhost:4200** (`App:WebApplication` en `cod.data` / `cod.auth`).

Contrato: `api/v2/{Controller}/{Action}`. Ejemplo: `Distributor/GetAll` ↔ `src/app/views/data/distributor/`.

## Módulos que se espejan

| Backend (`cod.data` / `cod.application`) | Frontend (`src/app/views`) |
|------------------------------------------|----------------------------|
| `Route` | `data/route` |
| `Distributor` | `data/distributor` |
| `Product`, `Vendor`, `Customer`, `Truck` | `data/product`, `vendor`, `customer`, `truck` |
| `UnitOfMeasure`, `ProductRecipe` | `operation/unit-of-measure`, `operation/product-recipe` |
| `Kardex`, `Production`, `WarehouseTransfer` | `operation/inventory`, `operation/kardex`, `operation/production`, `operation/warehouse-transfer` |
| `Sale`, `Expense`, `Invoice`, `Payment`, `PaymentSchedule` | `operation/sale`, `expense`, `invoice`, `payment`, `payment-schedule` |
| Users (`cod.auth`) | `auth/user` |

Todas las grillas `dx-data-grid` muestran el filtro de encabezado de cada columna (`dxo-header-filter` visible), tanto en listados como en el detalle.

Menú **Inventario** y **Camiones** (`page-menus.ts`) piden permiso. El mismo código está en `AspNetRoles`. Inventario muestra el saldo de la bodega elegida (abre en Principal) y la entrada o salida usa esa bodega. Kardex es el histórico del día, con filtro de bodega, y solo consulta. El ítem del menú pide `OPERATION.KARDEX`. Transferencias (`warehouse-transfer`) en el web es consulta: fecha de inicio y fin, abre en el día de hoy, y el ojo abre el detalle. Crear, aceptar y rechazar siguen en el API y en la tablet. Recetas permite crear y editar. Unidades de medida y Camiones permiten crear, editar, desactivar y activar.

| Pantalla | Ver | Acciones |
|----------|-----|----------|
| Inventario | `OPERATION.INVENTORY` | `ENTRY`, `EXIT` |
| Transferencias | `OPERATION.WAREHOUSE_TRANSFER` | `CREATE`, `ACCEPT`, `REJECT` |
| Producción | `OPERATION.PRODUCTION` | `CREATE`, `CLOSE`, `CANCEL`, `CANCEL_LINE` |
| Kardex | `OPERATION.KARDEX` | — |
| Recetas | `OPERATION.PRODUCT_RECIPE` | `CREATE`, `UPDATE` |
| Unidades de medida | `OPERATION.UNIT_OF_MEASURE` | `CREATE`, `UPDATE`, `DISABLE`, `ENABLE` |
| Camiones | `DATA.TRUCK` | `CREATE`, `UPDATE`, `DISABLE`, `ENABLE` |
| Ordenes de compra | `OPERATION.PURCHASE_ORDER` | `CREATE`, `ADD_PRODUCT`, `APPROVE`, `UPDATE_INVOICE_TYPE`, `PROCESS`, `REVIEW`, `CANCEL`, `CLOSE`, `REJECT`, `RECALCULATE`, `APPROVE_PRICE`, `REJECT_PRICE`, `ADD_TAX`, `REMOVE_TAX` |
| Ventas | `OPERATION.SALE` | `CREATE`, `VIEW`, `UPDATE`, `DISABLE`, `ENABLE`, `CONSOLIDATE` |
| Programación de pagos | `OPERATION.PAYMENT_SCHEDULE` | `CREATE`, `VIEW`, `PARTIAL`, `FINISH` |
| Reporte de órdenes de compra | `OPERATION.PURCHASE_ORDER.REPORT` | — |
| Reporte de gastos de compra | `OPERATION.PURCHASE_ORDER.EXPENSE_REPORT` | — |
| Ranking de vendedores | `OPERATION.SALE.VENDOR_REPORT` | — |
| Productos vendidos | `OPERATION.SALE.PRODUCT_REPORT` | — |
| Contado y crédito | `OPERATION.SALE.PAYMENT_TYPE_REPORT` | — |
| Cantidades por ruta | `OPERATION.SALE.ROUTE_QUANTITY_REPORT` | — |

El listado de producción muestra fecha, turno y estado. El ojo abre el turno en solo lectura. En el web no se abre, no se cierra, no se anula ni se agregan líneas: eso queda en el API y en la tablet. `Production/Create` sin `productionShiftId` abre un turno nuevo; si esa fecha ya tiene ese tipo, abierto, cerrado o anulado, responde error. Con el id, la línea entra a ese turno si sigue abierto. Solo puede haber un turno abierto. Cerrar conserva el inventario. La materia prima sale de la bodega Producción y el producto terminado se queda ahí. Anular revierte esa bodega. Ver el listado usa `OPERATION.PRODUCTION`.

En Ventas, el lápiz usa `OPERATION.SALE.VIEW` y abre la venta. Si ya existe, ruta, tipo, cliente, fecha y cantidades se habilitan solo con `OPERATION.SALE.UPDATE`. Una venta con factura se puede ver, no editar. Al abrirla se muestran las líneas guardadas; un precio 0 se lee **Regalía**. Debajo del detalle, **Según control de salida** lista los botellones y los demás productos vendidos de ese control (salida + recargas + traspasos recibidos − retorno − traspasos entregados). Si no hay control de esa ruta en la fecha, se avisa. El vendedor es un campo bloqueado: al elegir la ruta se copia `vendor` y se guarda en la venta. El listado tiene la columna Vendedor. **Facturar al Contado** (`OPERATION.SALE.CONSOLIDATE`) abre la ruta y el rango del filtro, marca las ventas al contado sin factura y pide cuántos botes sacar de cada precio mayor a 0, más la cafetería, el cliente y la fecha. Sin cafetería no guarda. Guarda con `Sale/Consolidate` y refresca el listado. Si el mensaje no es `SUCCESS`, avisa y la factura queda. El pendiente de facturar también pide la cafetería antes de `InvoiceSale/CreateSaleInvoice` y avisa igual si el archivo no se pudo subir. El permiso está en `AspNetRoles` y no queda asignado a un rol.

En Gastos (`operation/expense`), el alta pide **Notas**. Si el gasto va con factura, esas notas se guardan también en la descripción de la factura y se ven al abrirla. Al elegir Contado aparece **Método de pago** en Transferencia y no es obligatorio. El saldo de esa factura queda en 0, con el pago ya registrado. Junto al proveedor, **Nuevo proveedor** solo se muestra al crear el gasto y con `DATA.VENDORS.CREATE`. Al editar no aparece. En el modal de proveedor, **Guardar** pide ese permiso al crear y `DATA.VENDORS.UPDATE` al editar. El basurero del listado usa `OPERATION.EXPENSE.DELETE` y borra el gasto y su factura. Si la factura ya está pagada o parcialmente pagada, muestra el error y no borra nada. El permiso está en `AspNetRoles` y no queda asignado a un rol.

En Rutas, el formulario y el listado tienen **Vendedor** (`vendor`), un texto libre.

En Reportes, además de facturas pendientes y los reportes de compra, están Ranking de vendedores (`sale/vendor-report`), Productos vendidos (`sale/product-report`), Contado y crédito (`sale/payment-type-report`) y Cantidades por ruta (`sale/route-quantity-report`). En productos, un clic abre la cantidad por precio. El servicio llama a `Sale/GetChartReport`. Cantidades por ruta llama a `Sale/GetRouteQuantityReport`: una fila por ruta y vendedor, con la cantidad de cada producto en el rango, sin partir por fecha, y una fila Total. Arriba se listan lunes a domingo de cada semana que entra en el rango. El filtro abre en la semana actual. El botón de la grilla exporta eso a Excel.

En Cafeterías, el formulario tiene el switch **Factura electrónica** (`usesElectronicInvoice`), apagado al crear. El listado muestra la columna Factura electrónica (Sí / No). En Correlativos, el formulario pide la cafetería y el listado la muestra. En facturas de venta, si esa cafetería usa factura electrónica y la factura no tiene documento, el listado y el detalle muestran **Guardar documento** con `OPERATION.INVOICE_SALE.PRINT`. Llama a `InvoiceSale/StoreDocument`. En el usuario, las alertas del inicio se marcan en la grilla. **Correlativos por vencer** avisa 30 días antes de la fecha límite o cuando quedan 100 números o menos, y al abrirla se ve la cafetería. El tipo `Vendor` se muestra como Vendedor. Ese tipo abre un selector múltiple de rutas activas y exige al menos una. Al iniciar sesión, `userAuth.routes` queda en `currentUser.routes` y el interceptor lo manda en `App.Routes`. `Route/GetAllActive` devuelve solo esas rutas si el header trae ids; si viene vacío, devuelve todas las activas. Ventas, gastos, facturas de compra y camiones piden esa lista. El catálogo de rutas sigue en `Route/GetAll`.

En Rutas (`data/route`), el formulario tiene el switch **Entrega regalía** (`deliversRegalia`). Encendido, un producto del talonario puede quedar en precio 0. Apagado, el precio tiene que ser mayor a 0. El listado muestra la columna Regalía (Sí / No). También tiene el switch **Da crédito** (`givesCredit`): se envía al crear y al editar, y `Route/GetById` lo regresa para dejar el switch como quedó guardado. El listado muestra la columna Crédito (Sí / No). Con el switch encendido, cada precio del talonario tiene **Mostrar al crédito** (`showCreditPrice`). No se escribe otro monto: si está marcado, el crédito usa ese precio. Solo una fila del mismo producto puede quedar marcada. `Route/GetById` y `Route/GetProductRoutePrices` devuelven el flag. La columna es `data.ProductRoutePrices.ShowCreditPrice` (`bit` no nulo, default falso). La migración `20261113154500_adding-show-credit-price` la crea y la enciende donde `CreditPrice` ya era mayor a 0.

En Productos, el bloque de proveedores y costo se muestra cuando el tipo es Materia prima o Compra. El nombre se guarda en mayúsculas. Cada línea pide proveedor, unidad, unidades por medida, costo, costo unitario y descuento. El listado muestra unidad y costo en esos dos tipos. Venta no pide proveedores.

La orden de compra no pide cafetería. La ruta es obligatoria. El menú **Ordenes de Compra** abre el listado; los reportes están bajo **Reportes**. Los productos salen de `Product/GetByVendor` (materia prima y compra) y cada línea guarda el `productVendorId`. **Ver Orden** abre el PDF con costos. **Ver Orden Proveedor** solo aparece en Aprobado y abre el mismo PDF sin precios, solo producto y cantidad. Los dos llevan el encabezado de la factura. El porcentaje inicial es el `taxRate` de ese producto (`0.15` si `Product.Tax` está encendido). **Agregar Impuesto** (`OPERATION.PURCHASE_ORDER.ADD_TAX`) lo pone en `0.15` y **Remover Impuesto** (`OPERATION.PURCHASE_ORDER.REMOVE_TAX`) lo deja en `0`. El alta guarda ese `taxPercentage`. La solicitud de cambio de precios vive en `/purchase-order/price-approval/:token` y solo se genera si la configuración `PURCHASE_ORDER_PRICE_APPROVAL` está en `true`. Aprobar y rechazar esa solicitud usan `OPERATION.PURCHASE_ORDER.APPROVE_PRICE` y `OPERATION.PURCHASE_ORDER.REJECT_PRICE`. Con la orden guardada y en estado Procesando, Pendiente de revisión o Completado, la pestaña **Facturas** lista las de esa orden. **Agregar Factura** (`OPERATION.INVOICE.CREATE`) solo aparece en Procesando. El alta pide el comprobante y lo envía en el mismo `Invoice/AddInvoice`. El formulario pide la ruta. El listado la muestra y filtra por ruta: la primera opción es Todas (0) y después van las rutas activas. **Enviar a Revisión** y **Cerrar Orden** se detienen sin factura activa, sin documento en cada factura, si todas las líneas siguen pendientes o parciales, o si el total recibido no coincide con las facturas a dos decimales. **Cerrar Orden** crea un gasto por cada factura que todavía no tiene, en la ruta de la orden, con el camión activo de esa ruta, y ligado a esa factura. El listado de facturas muestra la columna **Orden de Compra** con la referencia. Si la factura tiene orden, ese número abre `/purchase-order/update/:id` en una pestaña nueva. Agregar la factura no crea el gasto. Si la ruta no está activa, la orden no se cierra. Al reabrir con el lápiz se ve la imagen. Borrar usa `OPERATION.INVOICE.DELETE`. Si la factura está pagada o parcialmente pagada, muestra el error y no borra el gasto.

**Programación de pagos** está en Finanzas (`operation/payment-schedule`). El listado es `/payment-schedule`, el alta `/payment-schedule/create` y el detalle `/payment-schedule/view/:id`. El alta trae los saldos sin pagar y deja agregar proveedores. En la programación más reciente se agregan líneas y se guarda el real; **Pagado** lo deja en el monto a pagar. Cada línea tiene descripción. El detalle también tiene la pestaña Documentos (`PAYMENT_SCHEDULE`). Quien tenga `CREATE`, `VIEW`, `PARTIAL` o `FINISH` también necesita `OPERATION.PAYMENT_SCHEDULE` para ver el menú.

El control de salida (`operation/dispatch-control`) arma salida, recarga y retorno con `Product/GetAllActive?productType=1`. Con `DISPATCH_APPLY_STOCK` en `true`, la salida y la recarga restan la bodega Terminado y el retorno suma ahí lo que regresa. Los botes faltantes no entran a la bodega. El traspaso entre rutas no mueve bodega. Al guardar uno nuevo, si esa ruta ya tiene un control activo en esa fecha, se avisa y no se crea. Uno desactivado no bloquea. `DispatchControl/GetAll` devuelve un arreglo. El listado web filtra por ruta: la primera opción es **Todas** (0) y Planta no aparece. La tablet no manda `routeId`. En cada línea, los productos de ese control muestran despachado y retornado. Vendido sale solo cuando esa línea está cerrada, con el retorno ingresado. No hay un total del rango. Solo productos de venta. Al abrir un control ya guardado, los movimientos que vuelven son de ese mismo tipo. Al elegir la ruta, el camión y el vendedor se llenan solos y se muestran en el mismo recuadro de solo lectura. En el retorno se capturan los botes faltantes y las cestas; ambos pueden quedar en 0. Con el control abierto, permiso de editar y la configuración `DISPATCH_TRANSFER` en `true`, **Pasar botellones** elige la ruta que recibe, el producto y la cantidad. La otra ruta tiene que tener el control abierto el mismo día. En quien entrega se lee **Entregado a {ruta}** y en quien recibe **Recibido de {ruta}**. Anular lo quita de las dos si siguen abiertas. Si la clave no existe, se crea en `false` al abrir el control. El Excel lleva la columna Traspasos solo con la clave encendida. La app de la tablet llama a `DispatchControl/GetTransferSetting` y muestra el mismo botón solo con la clave en `true`.

Pantallas y menú: `src/app/config/page-menus.ts`.  
Línea gráfica: `docs/design-line.md` en el front.

## Levantar el front (desde WSL)

```bash
cd /root/proyectos/robert/fonti/fonti-app
npm install
ng serve
```
