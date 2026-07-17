create table Gender
(
	GenderId int primary key identity,
	GenderType char(1) not null check (GenderType in ('M','F'))
)