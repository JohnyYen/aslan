
# 🦁 Aslan – El león de NuGet

> Un wrapper poderoso y elegante para `nuget.exe` que ejecuta todos los comandos con un **feed de paquetes preconfigurado** que puede no consumir los datos. Ideal para equipos, entornos corporativos, CI/CD o cualquier desarrollador que quiera simplificar el uso de NuGet con feeds privados o mirrors.

🚀 Usa `aslan` como si fuera `nuget`, pero **sin tener que recordar `-Source` cada vez**.

---

## 🌟 ¿Por qué Aslan?

En muchos entornos (empresas, CI/CD, redes con proxy), los desarrolladores deben usar feeds de paquetes privados como:

- Azure Artifacts
- Nexus
- Artifactory
- Feeds locales

Pero eso obliga a escribir comandos como:

```bash
nuget install MiPaquete -Source https://mi-empresa.pkgs.visualstudio.com/...
```

¡Una y otra vez!

**Aslan soluciona esto**: configura el feed una vez en el código y olvídate de él. Solo ejecuta:

```bash
aslan install MiPaquete
```

Y listo. 🦁✨

---

## 🔧 Características

- ✅ Ejecuta cualquier comando de `nuget`: `install`, `restore`, `list`, `pack`, etc.
- ✅ Usa un **feed de paquetes predefinido** (configurable en el código)
- ✅ Respeta `-Source` si el usuario lo especifica
- ✅ 100% compatible con `nuget.exe`
- ✅ Fácil de distribuir: binario único (`aslan.exe`)
- ✅ Ideal para:
  - Equipos de desarrollo .NET
  - Automatización en CI/CD
  - Entornos con feeds privados
  - Onboarding de nuevos desarrolladores

---

## 🚀 Instalación

### Opción 1: Usar el binario (recomendado para equipos)

1. Descarga el binario desde `publish/` (generado con `dotnet publish`)
2. Añádelo al `PATH` o a una carpeta compartida
3. Ejecuta:

```bash
aslan install Newtonsoft.Json
```

### Opción 2: Compilar desde el código

```bash
git clone https://github.com/JohnyYen/aslan
cd aslan
dotnet publish -c Release -r win-x64 --self-contained true
```
---

## 🛠️ Uso

Una vez instalado, usa `aslan` como si fuera `nuget`:

```bash
aslan install Newtonsoft.Json
aslan restore MiProyecto.csproj
aslan list AutoMapper
aslan pack MiLibreria.csproj
aslan sources List
```

Todos los comandos que requieren un feed usarán automáticamente el configurado.

---

## 🔐 Feed de paquetes predeterminado

Actualmente, `aslan` está configurado para usar:

```
http://nexus.uclv.edu.cu/repository/nuget/
```

> Puedes cambiarlo fácilmente editando `Main.cs`.

---

## 🧩 ¿Quieres usar tu propio feed?

Edita el archivo `Main.cs` y modifica la línea:

```csharp
private static readonly string CustomFeed = "https://api.nuget.org/v3/index.json";
```

Por ejemplo:

```csharp
// Azure DevOps
private static readonly string CustomFeed = "https://pkgs.dev.azure.com/tuorg/proyecto/_packaging/tu-feed/nuget/v3/index.json";

// Nexus
private static readonly string CustomFeed = "https://nexus.tuempresa.com/repository/nuget-group/index.json";

// Artifactory
private static readonly string CustomFeed = "https://artifactory.tuempresa.com/artifactory/nuget-local/";
```

Luego vuelve a compilar:

```bash
dotnet publish -r win-x64 --self-contained true
```

---

## 🧪 Comandos soportados

| Comando | Descripción |
|--------|-------------|
| `install` | Instala un paquete |
| `restore` | Restaura paquetes de un proyecto |
| `update` | Actualiza paquetes |
| `list` | Lista paquetes disponibles |
| `pack` | Crea un paquete `.nupkg` |
| `sources` | Muestra fuentes configuradas |
| `setapikey` | Configura una API key |

> Todos los comandos son pasados directamente a `nuget.exe`.

---

## 🛠️ Desarrollo

Clona el repositorio y compila:

```bash
git clone https://github.com/JohnyYen/aslan
cd aslan
dotnet run -- install Newtonsoft.Json
```

