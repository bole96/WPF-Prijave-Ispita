# WPF – Prijave ispita

Desktop aplikacija za evidenciju prijava ispita i ocena. Projekat je napravljen kao vežba za kolokvijum iz PPP-a i demonstrira rad sa SQL Server bazom iz WPF aplikacije.

## Funkcionalnosti

- Prikaz studenata u tabeli sa imenom, prezimenom i godinom upisa.
- Prikaz detalja izabranog reda: ID studenta, ID predmeta i ocena.
- Dodavanje nove prijave uz proveru da li student već ima prijavu za isti predmet.
- Izmena ocene na postojećoj prijavi.
- Poništavanje ispita brisanjem prijave.

## Tehnologije

- C# i WPF (.NET Framework)
- XAML
- LINQ to SQL (`.dbml`)
- Microsoft SQL Server

## Pokretanje

1. Otvori `Rad sa studentima.sln` u Visual Studio-u.
2. Pripremi SQL Server bazu sa tabelama koje koristi projekat.
3. Podesi konekcioni string u `Rad sa studentima/App.config` da pokazuje na tvoju bazu.
4. Pokreni aplikaciju pritiskom na **F5**.

## Autor

[Aleksa Bošković](https://github.com/bole96)
