# 🔧 COPY-PASTE GUIDE FOR PROJECT FILES

## Instructions

1. **Close Visual Studio** (File → Close Solution)
2. Open each `.csproj` file in Notepad
3. **DELETE ALL content** and replace with the content below
4. **SAVE** each file
5. **DELETE** the `.csproj.new` files
6. **Reopen** the solution in Visual Studio

---

## 📄 File 1: `Domain\Domain.csproj`

**DELETE EVERYTHING** and paste this:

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

---

## 📄 File 2: `Application\Application.csproj`

**DELETE EVERYTHING** and paste this:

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

---

## 📄 File 3: `Infastructure\Infastructure.csproj`

**DELETE EVERYTHING** and paste this:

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

## 🗑️ Delete These 3 Files

After updating the .csproj files, delete:
- `Domain\Domain.csproj.new`
- `Application\Application.csproj.new`
- `Infastructure\Infastructure.csproj.new`

---

## 📋 Checklist

- [ ] Close Visual Studio
- [ ] Edit `Domain\Domain.csproj` (copy-paste above)
- [ ] Edit `Application\Application.csproj` (copy-paste above)
- [ ] Edit `Infastructure\Infastructure.csproj` (copy-paste above)
- [ ] Delete `Domain\Domain.csproj.new`
- [ ] Delete `Application\Application.csproj.new`
- [ ] Delete `Infastructure\Infastructure.csproj.new`
- [ ] Reopen solution in Visual Studio
- [ ] Build → Clean Solution
- [ ] Build → Rebuild Solution
- [ ] Verify NO BUILD ERRORS
- [ ] Reply: "Done - build successful"

---

**Questions? All the source code files are already created and ready to compile! ✅**
