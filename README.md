# The Apple Eater – Xbox Dev Mode

משחק האימה "האוכלת תפוחים" כאפליקציית UWP ל-Xbox Series X/S במצב Dev Mode.

## איך מקבלים את החבילה
1. בכל push, GitHub Actions בונה את המשחק אוטומטית (לשונית **Actions**, בערך 10 דקות).
2. בהרצה הירוקה האחרונה, תחת **Artifacts**, מורידים את `AppleEater-Xbox-x64` ופותחים את ה-zip.

## התקנה על ה-Xbox
1. ב-Xbox ב-Dev Mode פותחים את **Dev Home** ורואים את כתובת ה-Device Portal (למשל `https://192.168.1.20:11443`).
2. פותחים את הכתובת בדפדפן במחשב.
3. **Add** → בוחרים את הקובץ `AppleEater_1.0.0.0_x64.msix` (או `.appx`) → **Next**.
4. בשלב התלויות (dependencies) מוסיפים את שאר קבצי ה-`.appx` מה-zip (`Microsoft.VCLibs…` ו-`Microsoft.NET.Native…`) → **Start**.
5. המשחק יופיע ב-Dev Home בשם **The Apple Eater**. מומלץ לשנות שם את סוג האפליקציה ל-**Game** (View details → App type) כדי לקבל יותר משאבים.

## שליטה בשלט
| כפתור | פעולה |
|---|---|
| סטיק שמאלי | תנועה |
| סטיק ימני | כיוון הפנס |
| A / RT | זריקת תפוח |
| LT / LB | ריצה |
| X | הדלקה וכיבוי של הפנס |
| Menu | הפסקה |
| B | חזרה בתפריטים |

## מבנה
- `AppleEater/Web/index.html` – המשחק עצמו (HTML5 Canvas + WebAudio)
- `AppleEater/MainPage.xaml(.cs)` – WebView שמריץ את המשחק ומעביר אליו את השלט
- `.github/workflows/build.yml` – בנייה, חתימה ואריזה
