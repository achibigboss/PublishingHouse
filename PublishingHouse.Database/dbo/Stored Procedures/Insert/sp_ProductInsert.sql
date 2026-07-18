create procedure sp_ProductInsert
@ProductName nvarchar(250),
@Annotation nvarchar(500),
@ProductTypeId int,
@Isbn char(13),
@ReleaseDate datetime,
@PublisherId int,
@PageCount int,
@Address Nvarchar(500),
@Id int output
as
begin
	set nocount on;

	insert into Product (ProductName,Annotation,ProductTypeId,Isbn,ReleaseDate,PublisherId,PageCount,Address)
	values (@ProductName,@Annotation,@ProductTypeId,@Isbn,@ReleaseDate,@PublisherId,@PageCount,@Address)

	set @Id = SCOPE_IDENTITY();
	return 0;
end