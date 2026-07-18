create table Publisher
(
	PublisherId int primary key identity,
	Name nvarchar(50) not null,
	IsActive bit not null default 1,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)