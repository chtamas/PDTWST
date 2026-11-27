# PDTWST | Szakdolgozati demonstrációs alkalmazás

A PDTWST egy C# nyelven, .NET 8 és Windows Forms technológiával
fejlesztett, Oracle adatbázisra épülő órakönyvelési alkalmazás.

A repository az alkalmazás szakdolgozati demonstrációs változatát
tartalmazza. Az eredeti program vállalati hálózatra és belső
Oracle adatbázisra készült. A demonstrációs változat Oracle Cloud
adatbázist és fiktív tesztadatokat használ, így a vállalati
infrastruktúrától függetlenül is futtatható.

Az SAP és Report modulok nem képezik a saját fejlesztés részét,
ezért a demonstrációs változatban nem érhetők el.

## Futtatási követelmények

- Windows operációs rendszer
- Visual Studio 2022
- .NET 8 SDK
- .NET desktop development összetevő
- Aktív internetkapcsolat
- Külön mellékelt dbconfig.json konfigurációs fájl
- Külön mellékelt Oracle Wallet mappa

## Futtatás

1. A GitHub repository oldalán kattintson a zöld Code gombra,
   majd válassza a Download ZIP lehetőséget.

2. Csomagolja ki a letöltött ZIP fájlt egy tetszőleges mappába.

3. Másolja a külön mellékelt Oracle Wallet mappát a számítógépe
   egy tetszőleges könyvtárába.

4. Másolja a külön mellékelt dbconfig.json konfigurációs fájlt
   a PDTWST projektmappába, a PDTWST.csproj fájl mellé.

5. Kattintson jobb egérgombbal a dbconfig.json fájlra,
   válassza a Megnyitás ezzel lehetőséget, majd nyissa meg
   a Jegyzettömb alkalmazással.

6. A konfigurációs fájlban keresse meg a WalletPath mezőt,
   majd módosítsa annak értékét az Oracle Wallet mappa
   teljes elérési útjára.

   Példa:

   "WalletPath": "C:\\Oracle\\Wallet"

   Az elérési út közvetlenül arra a mappára mutasson,
   amelyben a tnsnames.ora, sqlnet.ora, cwallet.sso
   és ewallet.p12 fájlok találhatók.

   Az elérési út megadásakor dupla fordított perjelet
   használjon. A konfigurációs fájl többi értékét
   ne módosítsa.
   
8. A Ctrl + S billentyűkombinációval mentse el a módosításokat,
   majd zárja be a Jegyzettömböt.

9. Nyissa meg a PDTWST.sln fájlt Visual Studio 2022
   fejlesztőkörnyezetben, majd várja meg a szükséges
   NuGet-csomagok automatikus visszaállítását.

10. A Solution Explorer ablakban keresse meg a Form1.cs fájlt.
   Kattintson rá jobb egérgombbal, majd válassza a View Code
   lehetőséget.

11. Keresse meg a Global.userName változó értékadását.
    Az érték módosításával választhatja ki a tesztelni
    kívánt felhasználót.

    Példa:

    Global.userName = "demo01";

12. Mentse el a módosításokat a Ctrl + S billentyűkombinációval,
    majd az F5 billentyű megnyomásával indítsa el az alkalmazást.

## Tesztfelhasználók és jogosultságok

| Felhasználó | Jogosultság |
|---|---|
| demo01-től demo12-ig | Könyvelő |
| demo13-tól demo15-ig | Teamkoordinátor |
| demo16 | Vezető |
| demo17 | Adminisztrátor |
| demo18 | Számítások |
| demo19 | Komponenskezelés |
| demo20 | Könyvelő és komponenskezelés |

A különböző jogosultsági szintek kipróbálásához módosítsa
a Global.userName változó értékét, majd indítsa újra
az alkalmazást.

## Adatbiztonság

Biztonsági okokból az adatbázis csatlakozási adatait tartalmazó
dbconfig.json konfigurációs fájl és az Oracle Wallet mappa
nem része a GitHub repositorynak. Ezek külön kerülnek átadásra.

A demonstrációs adatbázis kizárólag fiktív tesztadatokat
tartalmaz.

## Készítő

Chlebda Tamás

Széchenyi István Egyetem

Mérnökinformatikus BSc, 2026
