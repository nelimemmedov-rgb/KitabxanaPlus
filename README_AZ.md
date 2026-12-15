# Kitabxana+

Visual Studio üçün Windows Forms elektron kitabxana layihəsi. Kitab kataloqu, oxucu qeydiyyatı, kitab verib-qaytarma, gecikmə izləmə və CSV hesabatı var. Məlumatlar kompüterdə JSON faylına yazılır; SQL Server və əlavə NuGet paketi tələb olunmur.

## Visual Studio-da açmaq

1. ZIP faylını çıxardın (**Extract All / Hamısını çıxart**).
2. `KitabxanaPlus.sln` faylını Visual Studio 2022-də açın.
3. Lazım gələrsə, **.NET desktop development** workload-u və .NET 8 SDK-nı quraşdırın.
4. Solution-u **Build** edin, sonra **F5** basın.

## Formaları dizaynerdə dəyişmək

Solution Explorer-də `Forms` qovluğunu genişləndirin. Məsələn, `BooksForm.cs` üzərinə sağ klikləyib **View Designer** seçin. Forma `BooksForm.Designer.cs` faylı ilə birlikdə hazırlanıb; dizaynerdə idarəetmə elementlərini seçib yerini, ölçüsünü və xassələrini dəyişə bilərsiniz.

Layihədə beş ayrıca forma var:

- `DashboardForm` — icmal və bölmələrə keçid.
- `BooksForm` — kitab əlavə etmə, redaktə, silmə və axtarış.
- `MembersForm` — oxucu qeydiyyatı və məlumatların idarəsi.
- `LoansForm` — kitab vermə, qaytarma və gecikmə filtri.
- `ReportsForm` — kitab statistikası, gecikmiş borclar və CSV ixracı.

İlk açılışda nümunə kitab və oxucular görünür. Sonrakı dəyişikliklər `%LOCALAPPDATA%\KitabxanaPlus\kitabxana.json` faylında avtomatik saxlanılır. Başqa qovluq istifadə etmək üçün `KITABXANA_DATA_DIR` mühit dəyişənində yol göstərin.
