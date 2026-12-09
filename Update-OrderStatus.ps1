param(
    [Parameter(Mandatory=$true)][Guid]$OrderId,
    [Parameter(Mandatory=$true)][ValidateSet('Preparing','OutForDelivery','Delivered')][string]$Status
)
$stage=@{Preparing=1;OutForDelivery=2;Delivered=3}[$Status]
$db=New-Object System.Data.SqlClient.SqlConnection 'Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Initial Catalog=DogShopMN'
try {
    $db.Open()
    $cmd=$db.CreateCommand()
    $cmd.CommandText=@"
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS(SELECT 1 FROM Sales WHERE Id=@id) THROW 50001,N'Захиалга олдсонгүй.',1;
DECLARE @current int=(SELECT Stage FROM OrderProgress WITH(UPDLOCK,HOLDLOCK) WHERE Id=@id);
IF EXISTS(SELECT 1 FROM CancelledOrders WITH(UPDLOCK,HOLDLOCK) WHERE Id=@id) THROW 50003,N'Захиалга цуцлагдсан.',1;
IF ISNULL(@current,0)<>@stage
BEGIN
    IF ISNULL(@current,0)+1<>@stage THROW 50002,N'Дараагийн төлөвийг дарааллаар сонгоно уу.',1;
    IF @current IS NULL INSERT OrderProgress(Id,Stage) VALUES(@id,@stage);
    ELSE UPDATE OrderProgress SET Stage=@stage WHERE Id=@id;
END;
COMMIT;
"@
    $null=$cmd.Parameters.AddWithValue('@id',$OrderId)
    $null=$cmd.Parameters.AddWithValue('@stage',$stage)
    $null=$cmd.ExecuteNonQuery()
    Write-Output "$OrderId · $Status"
} finally { $db.Dispose() }

