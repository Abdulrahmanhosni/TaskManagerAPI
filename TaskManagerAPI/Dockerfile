# مرحلة البناء
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# نسخ ملف المشروع واستعادة الحزم
COPY ["TaskManagerAPI.csproj", "./"]
RUN dotnet restore "TaskManagerAPI.csproj"

# نسخ باقي الملفات وبناء التطبيق
COPY . .
RUN dotnet publish "TaskManagerAPI.csproj" -c Release -o /app/publish

# مرحلة التشغيل
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# تحديد البورت
EXPOSE 8080

ENTRYPOINT ["dotnet", "TaskManagerAPI.dll"]
