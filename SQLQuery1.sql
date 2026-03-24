create table ParkingMesto(
ID int primary key identity,
Mesto Varchar (50)
);

CREATE TABLE ParkingZauzeto (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Mesto NVARCHAR(50),
    Ime NVARCHAR(50),
    Prezime NVARCHAR(50),
    JMBG NVARCHAR(13),
    ModelAuta NVARCHAR(50),
    VremePocetka DATETIME,
    VremeZavrsetka DATETIME NULL
);

CREATE TABLE ParkingConfig (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CenaPoSatu DECIMAL(10,2) NOT NULL
);



	

	use ParkingServices

		ALTER TABLE ParkingZauzeto
ADD 
    UkupnaMinutaza INT NULL,
    CenaPoSatu DECIMAL(10,2) NULL,
    UkupanIznos DECIMAL(10,2) NULL;