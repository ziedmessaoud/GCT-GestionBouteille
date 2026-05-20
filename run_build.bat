@echo off
cd /d "C:\Users\Zied\Desktop\PFE\PFE CYCLE\GCT\20080804-Backup\Hakim.GestionBouteille"
"C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe" Hakim.GestionBouteille.csproj /p:Configuration=Debug /verbosity:minimal > "C:\Users\Zied\Desktop\PFE\PFE CYCLE\GCT\20080804-Backup\build_out.txt" 2>&1
