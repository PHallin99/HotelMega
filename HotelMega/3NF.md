3NF Analys - HotelMega Databas
Vad är 3NF?
3NF (Third Normal Form) är den tredje normalformen i databasnormalisering. Ett databasschema är i 3NF om det uppfyller följande krav:

1NF (Första Normalformen): Alla värden är atomära (odelbara), inga repetitiva grupper
2NF (Andra Normalformen): Inga partiella beroenden på sammansatta primärnycklar
3NF (Tredje Normalformen): Inga transitiva beroenden
Transitiva Beroenden (Vad 3NF Löser)
Ett transitivt beroende uppstår när:

Kolumn A bestämmer Kolumn B
Kolumn B bestämmer Kolumn C
Därför bestämmer Kolumn A indirekt Kolumn C
Exempel som bryter mot 3NF:

Booking(Id, StartDate, EndDate, CustomerId, RoomId, RoomType)
↑ RoomType bestäms indirekt av Id → RoomId → Room
HotelMega Databas - Tabellanalys
Tabell: Room
Kolumn	Typ	Beskrivning
Id	int	Primärnyckel
RoomType	enum	Typ av rum (Single/Double)
Beds	int	Antal sängar
IsBooked	bool	Om rummet är bokat
IsOutOfOrder	bool	Om rummet är ur funktion
Deleted	bool	Mjuk radering
Analys:

Varje kolumn är atomär ✅
RoomType är en direkt egenskap för rummet, inte härlett från en annan tabell ✅
Inga transitiva beroenden ✅
Tabell: Customer
Kolumn	Typ	Beskrivning
Id	int	Primärnyckel
FirstName	string	Förnamn
SurName	string	Efternamn
Deleted	bool	Mjuk radering
Analys:

Alla kolumner är atomära ✅
Namn är direkta egenskaper för kunden ✅
Inga transitiva beroenden ✅
Tabell: Booking
Kolumn	Typ	Beskrivning
Id	int	Primärnyckel
StartDate	DateTime	Incheckningsdatum
EndDate	DateTime	Utcheckningsdatum
CustomerId	int	Främmande nyckel till Customer
RoomId	int	Främmande nyckel till Room
CheckInDate	DateTime	Faktiskt incheckningstid
CheckOutDate	DateTime	Faktiskt utcheckningstid
IsPaid	bool	Om betalning mottagits
Analys:

Datum är atomära ✅
CustomerId och RoomId är främmande nycklar ✅
CheckInDate och CheckOutDate är specifika för bokningen ✅
Inga transitiva beroenden ✅
Jämförelse: Fel vs Korrekt Design
❌ FEL (Bryter mot 3NF)
Booking:
- Id (PK)
- StartDate
- EndDate
- CustomerId (FK)
- RoomId (FK)
- RoomType ← TRANSITIVT! (Bestäms av RoomId)
- CustomerName ← TRANSITIVT! (Bestäms av CustomerId)
  ✅ RÄTT (Uppfyller 3NF)
  Booking:
- Id (PK)
- StartDate
- EndDate
- CustomerId (FK) → Peikar på Customer
- RoomId (FK) → Peikar på Room
- CheckInDate
- CheckOutDate
- IsPaid

Room (separat tabell):
- Id (PK)
- RoomType ← Direkt egenskap för rummet
- Beds

Customer (separat tabell):
- Id (PK)
- FirstName ← Direkt egenskap för kunden
- SurName
  Slutsats
  HotelMega-databasen uppfyller samtliga 3NF-krav:

✅ 1NF: Alla värden är atomära (ingen data är grupperad)
✅ 2NF: Alla tabeller har enkla primärnycklar (int Id)
✅ 3NF: Inga transitiva beroenden - varje tabell lagrar endast data som direkt tillhör entiteten
Genom att använda främmande nycklar (CustomerId, RoomId) i Booking-tabellen istället för att duplicera data från andra tabeller, säkerställs databasens normalisering och dataintegritet.