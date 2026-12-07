# OOP-13400171

Nesne Yönelimli Programlama, dys assignment id: 13400171. 

Proje yapısı:
  - src/Homework.Libraries includes Homework.Libraries.Core as Entity abstract class which is used by both examples.
  - src/Homework.Libraries includes Homework.Libraries.Animal as Duck and Dog with Kuduz aşısı özellıgı
      Ozellik olarak abstract class' ve function overloading, interface ile override icerir   
  - src/Homework.Libraries includes Homework.Libraries.Municipality as only requested functionality with Entity id,
    using Interfaces.
  - src/Homework.Runtimes implementation bakimindan birbirinin kopyasi olan 2 adet console app icerir. 
    Bir JSON parsing loop ve RPC handler ile required functions.


- Arayuz Tauri kullanir ve frontend kismi basic html/js kullanir.

## AI Disclaimer 
- Homework.Libraries altındaki kodun tamamı insan tarafindan yazilmis ve tasarlanmıstır.
- Homework.Runtimes altındaki kodun bir kısmı AI destekli yazılmıştır.
- ui kısmındaki Rust kodu human-in-loop seklinde sadece feedback vererek "vibe" kodlanmistir.
- uı kısmındaki web kodu insan tarafından heavy AI destegi ile yazilmistir. 
- README mermaid chartlari AI tarafindan olusturulmustur.


## C# UML Class Diagrams

### Animal

```mermaid
classDiagram
    class Entity {
        <<abstract>>
        +Guid Id
        +DateTime CreatedAt
    }
    class Animal {
        <<abstract>>
        +string Name
        +bool RabiesVaccinated
        +Animal(string name)
        +IsVaccinatedAgainstRabies() string
    }
    class ICanSpeak {
        <<interface>>
        +SesCikar() string
    }
    class Dog {
        -string _sound
        +Dog(string name, string sound)
        +IsVaccinatedAgainstRabies() string
        +IsVaccinatedAgainstRabies(bool isGonna) string
        +SesCikar() string
    }
    class Duck {
        -string _sound
        +Duck(string name, string sound)
        +IsVaccinatedAgainstRabies() string
        +SesCikar() string
    }

    Entity <|-- Animal
    Animal <|-- Dog
    Animal <|-- Duck
    ICanSpeak <|.. Dog
    ICanSpeak <|.. Duck
```


### Municipality

```mermaid
classDiagram
    class Entity {
        <<abstract>>
        +Guid Id
        +DateTime CreatedAt
    }
    class ITasimaAraci {
        <<interface>>
        +int Capacity
        +string RouteNumber
        +YolcuAl() string
        +UcretTahsilEt() string
    }
    class Bus {
        +int Capacity
        +string RouteNumber
        +Bus(int capacity, string routeNumber)
        +YolcuAl() string
        +UcretTahsilEt() string
    }
    class Metro {
        +int Capacity
        +string RouteNumber
        +Metro(int capacity, string routeNumber)
        +YolcuAl() string
        +UcretTahsilEt() string
    }

    Entity <|-- Bus
    Entity <|-- Metro
    ITasimaAraci <|.. Bus
    ITasimaAraci <|.. Metro
```

## Kurulum ve çalıştırma

**Gereksinimler** · .NET 10 SDK, Node.js ve npm, Rust ve Cargo.

Tauri gereksinimleri icin [Tauri](https://v2.tauri.app/start/prerequisites/)

- C# uygulamalari once publish edilmeli sonra sidecar yontemi ile tauri ile bundle edilmektedir. 

### 1. Publish C# Applications
- from `src`:

```zsh
dotnet publish Homework.Runtimes/Homework.Runtime.Animal/Homework.Runtime.Animal.csproj \
  -c Release -o "$PWD/publish/animal"

dotnet publish Homework.Runtimes/Homework.Runtime.Municipality/Homework.Runtime.Municipality.csproj \
  -c Release -o "$PWD/publish/municipality"
```

### 2. Masaüstü arayüzünü başlat

- from `src`:

```zsh
project_dir="$PWD"
cd ui/ui
npm ci

HOMEWORK_DLL="$project_dir/publish/animal/Homework.Runtime.Animal.dll" \
MUNICIPALITY_DLL="$project_dir/publish/municipality/Homework.Runtime.Municipality.dll" \
npm run tauri dev
```

## User flow diagram


```mermaid
sequenceDiagram
    actor User as Kullanıcı
    participant Page as JavaScript sayfası
    participant Tauri as Rust / Tauri
    participant Runtime as Municipality çalışma zamanı

    User->>Page: Araç ekle
    Page->>Tauri: municipality_request
    Tauri->>Runtime: stdin üzerinden create isteği
    Runtime-->>Tauri: stdout üzerinden JSON yanıtı
    Tauri-->>Page: İstek sonucu
    Page-->>User: Araç seçeneği veya hata mesajı
```

```mermaid
flowchart TD
    UI["Tauri arayüzü · HTML ve JavaScript"] --> Rust["Tauri komutları · Rust"]
    Rust --> AnimalRuntime["Animal çalışma zamanı"]
    Rust --> MunicipalityRuntime["Municipality çalışma zamanı"]
    AnimalRuntime --> Animal["Animal kütüphanesi"]
    MunicipalityRuntime --> Municipality["Municipality kütüphanesi"]
    Animal --> Core["Core · Entity"]
    Municipality --> Core
    MunicipalityRuntime --> Core
```
