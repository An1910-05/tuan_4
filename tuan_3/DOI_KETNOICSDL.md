# Hướng dẫn đổi kết nối Database khi chuyển máy

## Mở file cần sửa

```
tuan_3/appsettings.Development.json
```

## Các mẫu connection string phổ biến

### 1. LocalDB (mặc định - Visual Studio)
```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=KhoGa;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

### 2. SQL Server Express (ví dụ máy tên KHANH)
```json
"DefaultConnection": "Server=KHANH\\SQLEXPRESS;Database=KhoGa;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

### 3. SQL Server Express (máy hiện tại, tên bất kỳ)
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=KhoGa;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

### 4. SQL Server với username/password
```json
"DefaultConnection": "Server=TEN_MAY\\SQLEXPRESS;Database=KhoGa;User Id=sa;Password=matkhau;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

## Sau khi đổi connection string

Chạy lại migration để tạo database trên máy mới:

```powershell
# Trong thư mục tuan_3:
dotnet ef database update
```

Hoặc chạy file SQL thủ công:
- Mở SQL Server Management Studio (SSMS)
- Kết nối đến server của bạn
- Chạy file `KhoGa_Database.sql`

## Lưu ý

- `appsettings.Development.json` override `appsettings.json` khi chạy ở chế độ Development
- Mỗi máy chỉ cần sửa `appsettings.Development.json`, không cần sửa `appsettings.json`
- Kiểm tra tên máy: mở CMD → gõ `hostname`
- Kiểm tra SQL Server instance: mở SQL Server Configuration Manager
