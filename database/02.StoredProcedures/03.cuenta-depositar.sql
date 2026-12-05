USE BD_TRANSACCIONES_LDCC;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Cuenta_Depositar
(
	@IdCuenta INT,
	@TipoMovimiento CHAR(1),
	@Importe DECIMAL(18,2)
)
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		--Validaciones

		IF @Importe IS NULL OR @Importe <= 0
		BEGIN
			;THROW 50005, N'El importe debe ser mayor que cero.', 1;
		END;

		IF @TipoMovimiento IS NULL OR @TipoMovimiento <> 'A'
		BEGIN
			;THROW 50006, N'Un depósito debe registrarse como abono.', 1;
		END;

		--Actualizar Saldo
		UPDATE dbo.Cuenta 
		SET SALDO_DE = SALDO_DE + @Importe,
			FECHA_MODIFICACION_DT = SYSDATETIME()
		WHERE PK_ID_CUENTA_IN = @IdCuenta;

		IF @@ROWCOUNT = 0
        BEGIN
            ;THROW 50009, N'No se pudo realizar el deposito.', 1;
        END;

		--Insertar Movimiento
		INSERT INTO dbo.Movimiento
		(
            FK_ID_CUENTA_IN,
            TIPO_CH,
            IMPORTE_DE
		)
		VALUES
		(
			@IdCuenta,
			@TipoMovimiento,
			@Importe
		);

		DECLARE @IdMovimiento INT = CONVERT(INT, SCOPE_IDENTITY());

		SELECT
			    m.PK_ID_MOVIMIENTO_IN AS Id,
				m.FK_ID_CUENTA_IN AS IdCuenta,
				m.FECHA_DT AS FechaMovimiento,
				m.TIPO_CH AS TipoMovimiento,
				m.IMPORTE_DE AS Importe,
				m.FECHA_MODIFICACION_DT AS FechaModificacion
		FROM dbo.MOVIMIENTO AS m
		WHERE m.PK_ID_MOVIMIENTO_IN = @IdMovimiento;

		COMMIT TRANSACTION;
	END TRY
	 BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END
GO
