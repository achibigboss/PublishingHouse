create table Product
(
	ProductId int primary key identity,
	ProductName nvarchar(250) not null check(len(ProductName) > 2),
	Annotation nvarchar(500) null check(len(Annotation) > 100),
	ProductTypeId int not null references ProductType(ProductTypeId),
	Isbn char(13) not null,
	ReleaseDate datetime not null,
	PublisherId int not null references Publisher(PublisherId),
	PageCount int,
	Address Nvarchar(500),
	IsActive bit not null default 1,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)