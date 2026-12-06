USE BD_TRANSACCIONES_LDCC;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Cuentas_transaccion
(
	@IdCuentaOrigen INT,
	@IdCuentaDestino INT,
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

		IF @IdCuentaOrigen = @IdCuentaDestino
		BEGIN
			;THROW 50010, N'Las cuentas de origen y destino deben ser distintas.', 1;
		END;

		IF EXISTS
		(
			SELECT 1
			FROM dbo.CUENTA AS origen
			INNER JOIN dbo.CUENTA AS destino
				ON destino.PK_ID_CUENTA_IN = @IdCuentaDestino
			WHERE origen.PK_ID_CUENTA_IN = @IdCuentaOrigen
			  AND origen.FK_ID_MONEDA_IN <> destino.FK_ID_MONEDA_IN
		)
		BEGIN
			;THROW 50011, N'Las cuentas deben tener la misma moneda.', 1;
		END;

		-- Cuenta de origen (Descontar)
		UPDATE dbo.CUENTA
		SET SALDO_DE = SALDO_DE - @Importe,
			FECHA_MODIFICACION_DT = SYSDATETIME()
		WHERE PK_ID_CUENTA_IN = @IdCuentaOrigen
			AND SALDO_DE >= @Importe;
		
		 IF @@ROWCOUNT = 0
        BEGIN
            ;THROW 50012, N'No se pudo actualizar la cuenta de origen', 1;
        END;

		-- Cuenta de destino (Incrementar)
		UPDATE dbo.CUENTA
		SET SALDO_DE = SALDO_DE + @Importe,
			FECHA_MODIFICACION_DT = SYSDATETIME()
		WHERE PK_ID_CUENTA_IN = @IdCuentaDestino;

		IF @@ROWCOUNT = 0
			BEGIN
				;THROW 50013, N'No se pudo actualizar la cuenta de destino.', 1;
			END;

		-- Registro en Movimiento
		 INSERT INTO dbo.MOVIMIENTO
        (
            FK_ID_CUENTA_IN,
            TIPO_CH,
            IMPORTE_DE
        )
        VALUES
        (
            @IdCuentaOrigen,
            'D',
            @Importe
        );

        DECLARE @IdMovimientoOrigen INT =
            CONVERT(INT, SCOPE_IDENTITY());

		 INSERT INTO dbo.MOVIMIENTO
        (
            FK_ID_CUENTA_IN,
            TIPO_CH,
            IMPORTE_DE
        )
        VALUES
        (
            @IdCuentaDestino,
            'A',
            @Importe
        );

        DECLARE @IdMovimientoDestino INT =
            CONVERT(INT, SCOPE_IDENTITY());

		COMMIT TRANSACTION;
		
		SELECT
            m.PK_ID_MOVIMIENTO_IN AS Id,
            m.FK_ID_CUENTA_IN AS IdCuenta,
            m.FECHA_DT AS FechaMovimiento,
            m.TIPO_CH AS TipoMovimiento,
            m.IMPORTE_DE AS Importe,
            m.FECHA_MODIFICACION_DT AS FechaModificacion
        FROM dbo.MOVIMIENTO AS m
        WHERE m.PK_ID_MOVIMIENTO_IN IN
        (
            @IdMovimientoOrigen,
            @IdMovimientoDestino
        )
        ORDER BY
            CASE
                WHEN m.PK_ID_MOVIMIENTO_IN = @IdMovimientoOrigen THEN 1
                ELSE 2
            END;

	END TRY
	 BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END
GO
