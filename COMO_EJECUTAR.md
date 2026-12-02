# ▶️ Cómo ejecutar ConviTEC

Guía rápida para levantar las sedes. Para el detalle completo (instalación, API, código) vea [INSTRUCCIONES.md](INSTRUCCIONES.md).

| Escenario | Comandos por vez | Necesita Docker |
|---|---|---|
| [A. Todo en una computadora](#-a-todo-en-una-computadora) | 1 | Sí (o use la variante HTTP) |
| [B. Dos computadoras](#-b-dos-computadoras) | 1 en cada una | Solo la computadora 1 |

> 💡 Todos los comandos se ejecutan en **PowerShell**, dentro de la carpeta raíz del proyecto (donde está `ConviTEC.sln`).

---

## 🧰 Preparación (solo la primera vez)

### En cualquier computadora que vaya a abrir sedes

1. Instale **Git**: https://git-scm.com/download/win
2. Instale el **.NET 8 SDK** (el *SDK*, no solo el runtime): https://dotnet.microsoft.com/download/dotnet/8.0
3. Cierre y vuelva a abrir PowerShell, y compruebe:
   ```powershell
   git --version
   dotnet --list-sdks
   ```
4. Clone el proyecto y compílelo:
   ```powershell
   git clone <url-del-repositorio> ConviTEC
   cd ConviTEC
   dotnet build ConviTEC.sln
   ```

### Solo en la computadora que tendrá RabbitMQ (computadora 1)

5. Instale **Docker Desktop**: https://www.docker.com/products/docker-desktop
6. Abra el firewall. En PowerShell **como administrador**:
   ```powershell
   New-NetFirewallRule -DisplayName "ConviTEC" -Direction Inbound -Protocol TCP -LocalPort 5672,15672,5001-5004 -Action Allow -Profile Any
   ```
   `-Profile Any` hace que la regla también funcione en redes "Públicas", como el hotspot de un celular.

> ✅ Ya no hay que crear el usuario de RabbitMQ ni editar `sedes.json` a mano: el script lo hace o no lo necesita.

### Si el proyecto ya estaba clonado y hay cambios nuevos

```powershell
git pull
```

Si `git pull` se queja de `datos_ejemplo/sedes.json`, descarte el cambio local con `git checkout -- datos_ejemplo/sedes.json` y vuelva a intentarlo.

---

## 🖥️ A. Todo en una computadora

1. Abra **Docker Desktop** y espere a que diga que está corriendo.
2. Ejecute:
   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -IniciarRabbit
   ```
3. Se abren **4 ventanas**, una por sede. Espere a que cada una diga `Abra en el navegador: ...`.
4. Abra en el navegador:

   | Sede | Dirección |
   |---|---|
   | Liberia (LIB) | http://127.0.0.1:5001 |
   | Alajuela (ALA) | http://127.0.0.1:5002 |
   | San José (SJO) | http://127.0.0.1:5003 |
   | Limón (LIM) | http://127.0.0.1:5004 |

**Variante sin Docker:** las sedes se envían los mensajes por HTTP.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Transporte Http
```

---

## 🖥️🖥️ B. Dos computadoras

Ejemplo: la **computadora 1** tiene RabbitMQ y las sedes LIB y ALA, y la **computadora 2** tiene SJO y LIM.

> ⚠️ Las dos computadoras deben estar en **la misma red** (el mismo Wi-Fi o el mismo hotspot).

### Paso 1: computadora 1 (siempre primero)

1. Apague cualquier VPN (por ejemplo, Cloudflare WARP).
2. Abra **Docker Desktop** y espere a que esté corriendo.
3. Ejecute:
   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes LIB,ALA -IniciarRabbit
   ```
4. Al final, el script muestra la IP de la computadora. **Anótela**:
   ```
   IP de esta computadora (para la otra computadora):
      Wi-Fi: 192.168.10.149
   ```

### Paso 2: computadora 2

5. Ejecute el comando con la IP que anotó:
   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes SJO,LIM -RabbitHost 192.168.10.149
   ```
6. Si aparece **"No se llega a ... en el puerto 5672"**, el script se detiene sin abrir sedes. Revise la [tabla de problemas](#-problemas-comunes).

### Paso 3: comprobar

| Qué revisar | Qué debe verse |
|---|---|
| Páginas | Computadora 1: http://127.0.0.1:5001 y :5002. Computadora 2: http://127.0.0.1:5003 y :5004 |
| Encabezado de cada sede | Etiqueta con punto **verde** "Conectada con las otras sedes" (punto rojo y "Sin conexión: trabaja sola" = esa sede trabaja sola; al pasar el mouse se ve el detalle) |
| Pestaña *Catálogo de la red* | Columnas LIB, ALA, SJO y LIM con cantidades |
| Panel de RabbitMQ: `http://<IP computadora 1>:15672` (usuario `convitec`, clave `convitec123`) | Colas `sede.LIB`, `sede.ALA`, `sede.SJO` y `sede.LIM` |
| Pedido de prueba: en LIB, pida leche con destino Cañas | Se acepta con "Sedes participantes: SJO…" y el inventario de SJO baja |

---

## 📌 Reglas importantes

- **Cada sede se abre en una sola computadora a la vez.** Si LIB se abre en dos, ambas leen de la misma cola y el inventario queda inconsistente. Sí se pueden repartir como quiera: 2 y 2, 3 y 1…
- **Los datos de una sede viven en la computadora donde se usó** (`data/<SEDE>/`). Si mueve una sede a otra computadora, empieza con el inventario de ejemplo.
- **La IP puede cambiar** al cambiar de red o al reconectarse al hotspot. Siempre use la que imprime el script de la computadora 1.
- **Con RabbitMQ no hay que editar `sedes.json`.** Solo se edita (con la IP real de cada sede, igual en ambas computadoras) si usa `-Transporte Http` entre dos computadoras.

---

## ⚙️ Opciones del script `iniciar_sedes.ps1`

| Opción | Para qué | Ejemplo |
|---|---|---|
| `-Sedes` | Qué sedes abrir (por defecto, las 4) | `-Sedes LIB,ALA` |
| `-IniciarRabbit` | Arranca RabbitMQ en Docker (lo crea si no existe), espera a que esté listo y crea el usuario `convitec` | `-IniciarRabbit` |
| `-RabbitHost` | IP de la computadora con RabbitMQ (por defecto, `localhost`) | `-RabbitHost 192.168.10.149` |
| `-Transporte` | `RabbitMQ` (por defecto) o `Http` | `-Transporte Http` |
| `-RabbitUsuario` / `-RabbitContrasena` | Otro usuario de RabbitMQ (por defecto, `guest` en local y `convitec` en remoto) | `-RabbitUsuario otro -RabbitContrasena clave` |
| `-SinCompilar` | Abre las sedes sin compilar antes (más rápido si no hubo cambios) | `-SinCompilar` |

---

## 🧹 Cerrar y reiniciar

| Quiero… | Hago… |
|---|---|
| Cerrar las sedes | Cierre sus ventanas (o `Ctrl + C`). Los datos ya se guardan tras cada operación |
| Cerrar procesos que quedaron abiertos | `Stop-Process -Name ConviTEC.Web -Force` |
| Apagar RabbitMQ | `docker stop rabbitmq` |
| Empezar con datos limpios | Cierre las sedes y borre la carpeta `data/` en cada computadora |

---

## 🛠️ Problemas comunes

| Síntoma | Solución |
|---|---|
| "No se llega a ... en el puerto 5672" | Misma red en ambas computadoras · IP correcta · Docker corriendo en la computadora 1 · VPN apagada · regla de firewall creada |
| "No se pudo iniciar RabbitMQ" | Abra Docker Desktop y espere a que termine de arrancar |
| Etiqueta del encabezado en rojo ("Sin conexión: trabaja sola") | Cierre esa sede y vuelva a correr el script de esa computadora |
| Los pedidos se cancelan por tiempo agotado | La sede proveedora no está abierta o está conectada a otro RabbitMQ |
| Falta una sede en el *Catálogo de la red* | Reinicie esa sede después de que las demás estén abiertas |
| "Address already in use" | Esa sede ya está abierta en otra ventana |
| `dotnet` no se reconoce | Falta el .NET 8 SDK o no se reabrió PowerShell después de instalarlo |
| PowerShell no deja ejecutar el script | Use el comando completo con `-ExecutionPolicy Bypass` |

---

## 🎤 Lista para el día de la presentación

- [ ] Probar una vez antes con el **hotspot del celular**
- [ ] Computadoras con **cargador** (el ahorro de batería puede cortar el Wi-Fi)
- [ ] **VPN apagada** en la computadora 1
- [ ] **Docker Desktop** abierto y corriendo
- [ ] Borrar `data/` si se quiere empezar con datos limpios
- [ ] Iniciar **primero la computadora 1**, anotar la IP y luego la computadora 2
- [ ] Revisar que la etiqueta de mensajería de cada sede tenga el punto **verde** y que el *Catálogo de la red* tenga las 4 sedes
- [ ] Las fuentes de la página vienen de Google Fonts: sin internet se ve con Segoe UI o Arial (funciona igual)
- [ ] Plan B: si la red falla, abrir las 4 sedes en una sola computadora (escenario A)
