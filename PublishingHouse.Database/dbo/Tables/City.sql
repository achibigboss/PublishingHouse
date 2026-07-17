create table City
(
	CityId int primary key identity,
	CountryId int not null references Country(CountryId),
	Name nvarchar(50) not null,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)