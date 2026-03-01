# ⚠️ MANUAL STEP REQUIRED - PROJECT FILES UPDATE

## Why This Step is Needed
The IDE has the solution open, which prevents me from editing the `.csproj` files directly. You need to manually update these 3 project files.

---

## 📝 STEP 1: Close the Solution in Visual Studio
1. Open Visual Studio
2. **Close the solution** (File → Close Solution)
3. Come back to this task once closed

---

## 📝 STEP 2: Replace These 3 Project Files

### **File 1: `Domain\Domain.csproj`**
Replace ALL content with:
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

</Project>
```

### **File 2: `Application\Application.csproj`**
Replace ALL content with:
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Domain\Domain.csproj" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
    <PackageReference Include="FluentValidation" Version="11.9.1" />
    <PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.1" />
  </ItemGroup>

</Project>
```

### **File 3: `Infastructure\Infastructure.csproj`**
Replace ALL content with:
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Domain\Domain.csproj" />
    <ProjectReference Include="..\Application\Application.csproj" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.0" />
  </ItemGroup>

</Project>
```

---

## 📝 STEP 3: Also Delete These Helper Files (No Longer Needed)
- Delete: `Domain\Domain.csproj.new`
- Delete: `Application\Application.csproj.new`
- Delete: `Infastructure\Infastructure.csproj.new`

(These were temporary files I created)

---

## 📝 STEP 4: Re-open the Solution
1. Open the solution again in Visual Studio
2. Clean and Rebuild the solution
3. Reply with **"Done - ready to continue"** when the build succeeds

---

## ✅ What's Already Been Created

Even without the project files being updated yet, these files already exist and are ready:

### Domain Layer (Complete)
```
Domain/
├── Entities/
│   ├── BaseEntity.cs           ✅
│   ├── Product.cs              ✅
│   └── Category.cs             ✅
├── Exceptions/
│   ├── NotFoundException.cs     ✅
│   └── ConflictException.cs     ✅
└── Interfaces/
    ├── IRepository.cs          ✅
    ├── IProductRepository.cs    ✅
    └── ICategoryRepository.cs   ✅

Application/
├── ApplicationMarker.cs         ✅

Infrastructure/
├── InfrastructureMarker.cs      ✅
```

Once you update the project files and rebuild, everything should compile perfectly! ✅
