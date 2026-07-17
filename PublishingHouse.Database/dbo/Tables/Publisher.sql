create table Publisher
(
	PublisherId int primary key identity,
	Name nvarchar(50) not null,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)