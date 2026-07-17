create table Country
(
	CountryId int primary key identity,
	Name varchar(50) not null,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)