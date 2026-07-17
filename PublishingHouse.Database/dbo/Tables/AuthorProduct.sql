create table AuthorProduct
(
	AuthorId int not null references Author(AuthorId),
	ProductId int not null references Product(ProductId)
	primary key(AuthorId, ProductId)
)