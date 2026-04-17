3NF Analys - HotelMega Databas
Vad är 3NF?
3NF (Third Normal Form) är den tredje normalformen i databasnormalisering. 
Ett databasschema är i 3NF om det uppfyller följande krav:

1NF (Första Normalformen): Alla värden är atomära, inga repetitiva grupper
2NF (Andra Normalformen): Inga delvisa beroenden på sammansatta PrimaryKeys
3NF (Tredje Normalformen): Inga transitiva beroenden

**Transitiva Beroenden** (Det som 3NF Löser)
Ett transitivt beroende uppstår när:

Kolumn A bestämmer Kolumn B
Kolumn B bestämmer Kolumn C
Därför bestämmer Kolumn A indirekt Kolumn C
Min HotelMega Databas följer 3NF då den inte har något av dessa "transitiva beteenden".
Jag har modellerat min databas utefter "separation of concern" och genom detta tänkande löser man något automatiskt
3NF i schemat.