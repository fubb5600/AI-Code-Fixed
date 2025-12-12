說明
----
此 ZIP 內含：
1) webapi/DTOs/AddTimeDto.cs
2) webapi/Controllers/Main/AddTimeController.cs
3) Program_patched.cs （已加入 DI：builder.Services.AddTransient<IAddTimeRepository, AddTimeRepository>();，插入位置：after IUserInfoRepository registration）

放置教學：
- 將 AddTimeDto.cs 放到：webapi/DTOs/
- 將 AddTimeController.cs 放到：webapi/Controllers/Main/
- 將 Program_patched.cs 取代你專案的 webapi/Program.cs（或自行比對後手動加入那一行 DI 登記）。

測試：
- GET /api/Main/AddTime            （預設取最新 1000 筆）
- GET /api/Main/AddTime?top=50     （取 50 筆）
- GET /api/Main/AddTime/1          （依 Id 取單筆）
