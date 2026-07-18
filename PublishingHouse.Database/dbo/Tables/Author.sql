create table Author
(
	AuthorId int primary key identity,
	FirstName nvarchar(50) not null,
	LastName nvarchar(50) not null,
	GenderId int not null references Gender(GenderId),
	IdNumber char(11) not null,
	BirthDay datetime not null,
	Cityid int not null references City(CityId),
	CountryId int not null references Country(CountryId),
	PhoneNumber char(50) check (len(PhoneNumber) > 4),
	Email varchar(50) not null, -- make validation 
	IsActive bit not null default 1,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)