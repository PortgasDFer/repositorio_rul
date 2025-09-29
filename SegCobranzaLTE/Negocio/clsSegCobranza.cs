using ConectorDB;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using SegCobranzaLTE.Models;

namespace SegCobranzaLTE.Negocio
{
    public class clsSegCobranza
    {

        public static DataTable getDataPoliza(double nPoliza, double nEndoso, double nRecibo)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_DatPoliza1", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int updateCobranza(string cSegui, double nControl)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("sp_UpdateCobranza", new { cSegui = cSegui, nControl = nControl });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_EjecCobranza()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_EjecCobranza", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_CatAgentes()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_SEL_CatAgentes", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_AgtesAsigEjec()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_AgtesAsigEjec", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_AgentesAsignaEjecutivo(int nAgente, string cusuarioReg, string cResponsa)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_AgentesAsignaEjecutivo", new { nAgente = nAgente, cusuarioReg = cusuarioReg, cResponsa = cResponsa });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_DelAgtesAsigEjec(int nasigID)
        {

            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_DelAgtesAsigEjec", new { nasigID = nasigID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetCatBancos()
        {

            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("SP_GetCatBancos", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_BusSolicitud(int nEndoso, int nPoliza)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_BusSolicitud", new { nEndoso = nEndoso, nPoliza = nPoliza });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_InsertPagosCobranza(long nPoliza, int nEndoso, int nRecibo, int nSolicitudID, double mMonto, string cFmaPgo, string cTpoPgo, string dFPago, string cBanco, int nCuenta, string cReferencia, string cRemesa, string cAplicado, string cTpoAplica, string dFAplica, string dFCaptura, string dFVencimiento, string dFDeposito, string cComentarios, string usuario, string cUsuarioRegistra, string cDevuelto, string cAnexo, string cTpoTarjeta)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_InsertPagosCobranza", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo, nSolicitudID = nSolicitudID, mMonto = mMonto, cFmaPgo = cFmaPgo, cTpoPgo = cTpoPgo, dFPago = dFPago, cBanco = cBanco, nCuenta = nCuenta, cReferencia = cReferencia, cRemesa = cRemesa, cAplicado = cAplicado, cTpoAplica = cTpoAplica, dFAplica = dFAplica, dFCaptura = dFCaptura, dFVencimiento = dFVencimiento, dFDeposito = dFDeposito, cComentarios = cComentarios, usuario = usuario, cUsuarioRegistra = cUsuarioRegistra, cDevuelto = cDevuelto, cAnexo = cAnexo, cTpoTarjeta = cTpoTarjeta });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GETMonto(long nPoliza, int nEndoso, int nRecibo)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("SP_GETMonto", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GETPrimaTotal(long nPoliza, int nEndoso, int nRecibo)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_GETPrimaTotal", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_AplicaPagos(long nPoliza, int nEndoso, int nRecibo, double Diff, string usuario)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_AplicaPagos", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo, Diff = Diff, usuario = usuario });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_UpdReciboElectronico(string valor, string usuario)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("sp_UpdReciboElectronico", new { valor = valor, usuario = usuario });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_EnvioFacturaPorRegistro(string POLIZA, string ENDOSO, string RECIBO, string USUARIO, int nControlID)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("sp_EnvioFacturaPorRegistro", new { POLIZA = POLIZA, ENDOSO = ENDOSO, RECIBO = RECIBO, USUARIO = USUARIO, nControlID = nControlID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_updIVA0(string USUARIO)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("sp_updIVA0", new { USUARIO = USUARIO });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetTmp_FacturaElectronica(string USUARIO)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("SP_GetTmp_FacturaElectronica", new { USUARIO = USUARIO });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetFacturaElectronica(string POLIZA, string ENDOSO, string RECIBO)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("SP_GetFacturaElectronica", new { NPOLIZA = POLIZA, ENDOSO = ENDOSO, RECIBO = RECIBO });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetPolizaERA(long nPoliza)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_GetPolizaERA", new { nPoliza = nPoliza });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetPagosFactura(int nControlId)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_GetPagosFactura", new { nControlId = nControlId });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetPolizas(long nPoliza)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_GetPolizas", new { nPoliza = nPoliza });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetTmp_FactElectronica(double nPOLIZA, double nENDOSO, double nRECIBO, string usuario)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("SP_GetTmp_FactElectronica", new { nPOLIZA = nPOLIZA, nENDOSO = nENDOSO, nRECIBO = nRECIBO, usuario = usuario });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_UPDcatFoliosFac(string serie)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("SP_UPDcatFoliosFac", new { serie = serie });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_UPDtmp_FacturaElectronica(string FECHA_EMISION, int ID_FACTURA)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("SP_UPDtmp_FacturaElectronica", new { FECHA_EMISION = FECHA_EMISION, ID_FACTURA = ID_FACTURA });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_PagoReciboElectronico(string POLIZA, string ENDOSO, string RECIBO, string TABLA, Decimal MONEY)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_PagoReciboElectronico", new { POLIZA = POLIZA, ENDOSO = ENDOSO, RECIBO = RECIBO, TABLA = TABLA, MONEY = MONEY });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SELV_DatosFacturaTot(long POLIZA, int ENDOSO, int RECIBO)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_SELV_DatosFacturaTot", new { POLIZA = POLIZA, ENDOSO = ENDOSO, RECIBO = RECIBO });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_INSTmpDesgloseFactura(long npoliza, int nendoso, int recibo, int nconsecutivo, bool ERA, int bndReimpresion)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_INSTmpDesgloseFactura", new { npoliza = npoliza, nendoso = nendoso, recibo = recibo, nconsecutivo = nconsecutivo, ERA = ERA, bndReimpresion = bndReimpresion });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelFacturaSalvamentoDetalle(int siniestro, string TIPO)
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("sp_SelFacturaSalvamentoDetalle", new { siniestro = siniestro, TIPO = TIPO });
            }
            catch (Exception)
            {
                throw;
            }
        }

        
        public static DataTable SP_SEL_TmpRecibosEnvMens(double nPoliza)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_TmpRecibosEnvMens", new { nPoliza = nPoliza });
            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Poliza(double nPoliza)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_Poliza", new { nPoliza = nPoliza });
            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable Sp_Sel_DirsEndPol(double nPoliza)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("Sp_Sel_DirsEndPol", new { nPoliza = nPoliza });
            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_COBRANZA_EDICION_RAPIDA(double nPoliza, double nEndoso, double nRecibo)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_COBRANZA_EDICION_RAPIDA", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_REPORTESSEGTEL()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_REPORTESSEGTEL", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Resposables()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_Sel_Resposables", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SELCATAREAS()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_SELCATAREAS", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Oficinas()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_Oficinas", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_EstSeg()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_Sel_EstSeg", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_selEstSol()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_selEstSol", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelTpoSol()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_SelTpoSol", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Agentes()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_Agentes", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelTpoDir()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_SelTpoDir", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Estados()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_Sel_Estados", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelCatMens()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_SelCatMens", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelCatReprogra()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_SelCatReprogra", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelBcos()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_SelBcos", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_selZonas()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_selZonas", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_FolioFactura()
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("sp_Sel_FolioFactura", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SELCATCORREOFACTURA()
        {
            try
            {
                return new DataAccess("DBTOOLS").getDataTable<object>("SP_SELCATCORREOFACTURA", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_TpoCancelacion()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_TpoCancelacion", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_CATESTATUSSEG()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_CATESTATUSSEG", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_CATFORMAPAGOSEG()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_CATFORMAPAGOSEG", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_CATTPOPAGO()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_CATTPOPAGO", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_COBRANZA(double nPoliza, double nEndoso, double nRecibo)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_COBRANZA", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_ETIQUETASCOBRANZA(double nPoliza, double nEndoso, double nRecibo)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_ETIQUETASCOBRANZA", new { nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_UsuEjec(string usuario)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("sp_UsuEjec", new { cusuario = usuario });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_DEL_COMENTARIOS(double nPoliza, double nEndoso, double nRecibo, string cUsuario)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_DEL_COMENTARIOS", new { nPoliza, nEndoso, nRecibo, cUsuario });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable Sp_Sel_RecibosXVencer(string dFInicio, string dFFinal)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("Sp_Sel_RecibosXVencer", new { dFInicio = dFInicio, dFFinal = dFFinal });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable Sp_Sel_RecMensuales(string dFInicio, string dFFinal)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("Sp_Sel_RecMensuales", new { dFInicio = dFInicio, dFFinal = dFFinal });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable Sp_Sel_RecTrimestral(string dFInicio, string dFFinal)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("Sp_Sel_RecTrimestral", new { dFInicio = dFInicio, dFFinal = dFFinal });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable Sp_Sel_RecSemestral(string dFInicio, string dFFinal)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("Sp_Sel_RecSemestral", new { dFInicio = dFInicio, dFFinal = dFFinal });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_INSERTCOBRANZA(double nPoliza, double nEndoso, double nRecibo, string cNombreA)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_INSERTCOBRANZA", new { nPoliza, nEndoso, nRecibo, cNombreA });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int sp_Segui_PolEsp()
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("sp_Segui_PolEsp", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_AVANCE_SEMANAL_DIARIO(string cusuario, int cboTipo, int cboAgente, string cResponsa, DateTime dtfecIni, DateTime dtFin)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_AVANCE_SEMANAL_DIARIO", new { cusuario = cusuario, cboTipo = cboTipo, cboAgente = cboAgente, cResponsa = cResponsa, dtfecIni = dtfecIni, dtFin = dtFin });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataSet Sp_CargaSeguimiento(string OPTION)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataSet<object>("Sp_CargaSeguimiento", new { OPTION = OPTION });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataSet Sp_CargaFormaPago(string OPTION)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataSet<object>("Sp_CargaFormaPago", new { OPTION = OPTION });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataSet Sp_CargaTipoPago(string OPTION)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataSet<object>("Sp_CargaTipoPago", new { OPTION = OPTION });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_Sel_Agentes_Ejecutivo(string cResponsa, int iOficina = 0)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_Sel_Agentes_Ejecutivo", new { cResponsa = cResponsa, nOfnaID = iOficina });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_GetSeguimientosByCelular(string Celular)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_GetSeguimientosByCelular", new { Celular = Celular });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_UpdEjecutivoPolizas(long poliza, DateTime dflimite, string cResponsa, string cUsuario)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_UpdEjecutivoPolizas", new { poliza = poliza, dflimite = dflimite, cResponsa = cResponsa, cUsuario = cUsuario });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string InsertarTarjetaCifrada(string valoresCSV, string tableName)
        {
            try
            {

                //string tableName = nTabla;

                int idxValues = valoresCSV.IndexOf("VALUES");
                if (idxValues == -1)
                    return "ERROR: No se encontró 'VALUES'.";

                string valores = valoresCSV.Substring(idxValues + 6).Trim();

                List<string> registros = new List<string>();
                int nivel = 0;
                int inicio = -1;

                for (int i = 0; i < valores.Length; i++)
                {
                    if (valores[i] == '(')
                    {
                        if (nivel == 0) inicio = i;
                        nivel++;
                    }
                    else if (valores[i] == ')')
                    {
                        nivel--;
                        if (nivel == 0 && inicio != -1)
                        {
                            registros.Add(valores.Substring(inicio, i - inicio + 1));
                            inicio = -1;

                        }
                    }
                }

                if (registros.Count == 0)
                    return "ERROR: No se detectaron registros.";


                SqlConnection conn = new SqlConnection();  //db.Conexion;
                conn.Open();

                string query = $@"
                                INSERT INTO [dbo].[{tableName}]
                                ([nPoliza], [nEndoso], [nFormaPagoID], [cNoTarjeta], [dfVigTarjeta], [cCodNegro],
                                 [mMonto], [mMontoSig], [cUsuario], [dfAlta], [cTitular], [cBanco], [cTpoTarjeta], [tDigitos])
                                VALUES (@nPoliza, @nEndoso, @nFormaPagoID, @cNoTarjeta, @dfVigTarjeta, @cCodNegro,
                                        @mMonto, @mMontoSig, @cUsuario, @dfAlta, @cTitular, @cBanco, @cTpoTarjeta, @tDigitos)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@nPoliza", SqlDbType.BigInt);
                    cmd.Parameters.Add("@nEndoso", SqlDbType.Int);
                    cmd.Parameters.Add("@nFormaPagoID", SqlDbType.Int);
                    cmd.Parameters.Add("@cNoTarjeta", SqlDbType.NVarChar, 20);
                    cmd.Parameters.Add("@dfVigTarjeta", SqlDbType.DateTime);
                    cmd.Parameters.Add("@cCodNegro", SqlDbType.NVarChar, 15);
                    cmd.Parameters.Add("@mMonto", SqlDbType.Decimal).Precision = 18; cmd.Parameters["@mMonto"].Scale = 2;
                    cmd.Parameters.Add("@mMontoSig", SqlDbType.Decimal).Precision = 18; cmd.Parameters["@mMontoSig"].Scale = 2;
                    cmd.Parameters.Add("@cUsuario", SqlDbType.NVarChar, 10);
                    cmd.Parameters.Add("@dfAlta", SqlDbType.DateTime);
                    cmd.Parameters.Add("@cTitular", SqlDbType.NVarChar, 150);
                    cmd.Parameters.Add("@cBanco", SqlDbType.NVarChar, 3);
                    cmd.Parameters.Add("@cTpoTarjeta", SqlDbType.NVarChar, 10);
                    cmd.Parameters.Add("@tDigitos", SqlDbType.NVarChar, 20);

                    foreach (var registro in registros)
                    {
                        var matches = Regex.Matches(registro, @"'(.*?)'|([^,()]+)");
                        List<string> valoresLista = new List<string>();

                        foreach (Match match in matches)
                            valoresLista.Add(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value.Trim());

                        if (valoresLista.Count != 14)
                            return $"ERROR: Se esperaban 14 valores pero se encontraron {valoresLista.Count}.";

                        // nPoliza
                        if (string.IsNullOrWhiteSpace(valoresLista[0]))
                            cmd.Parameters["@nPoliza"].Value = DBNull.Value;
                        else
                            cmd.Parameters["@nPoliza"].Value = Convert.ToInt64(valoresLista[0]);

                        // nEndoso
                        if (string.IsNullOrWhiteSpace(valoresLista[1]))
                            cmd.Parameters["@nEndoso"].Value = DBNull.Value;
                        else
                            cmd.Parameters["@nEndoso"].Value = Convert.ToInt32(valoresLista[1]);

                        // nFormaPagoID
                        if (string.IsNullOrWhiteSpace(valoresLista[2]))
                            cmd.Parameters["@nFormaPagoID"].Value = DBNull.Value;
                        else
                            cmd.Parameters["@nFormaPagoID"].Value = Convert.ToInt32(valoresLista[2]);

                        // cNoTarjeta
                        cmd.Parameters["@cNoTarjeta"].Value = string.IsNullOrWhiteSpace(valoresLista[3]) ? (object)DBNull.Value : valoresLista[3];

                        // dfVigTarjeta
                        if (string.IsNullOrWhiteSpace(valoresLista[4]) || valoresLista[4] == "null")
                            cmd.Parameters["@dfVigTarjeta"].Value = DBNull.Value;
                        else
                        {
                            DateTime dfVigTarjeta;
                            if (!DateTime.TryParseExact(valoresLista[4], "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dfVigTarjeta))
                                return $"ERROR: Fecha inválida (dfVigTarjeta): {valoresLista[4]}";
                            cmd.Parameters["@dfVigTarjeta"].Value = dfVigTarjeta;
                        }

                        // cCodNegro
                        cmd.Parameters["@cCodNegro"].Value = string.IsNullOrWhiteSpace(valoresLista[5]) ? (object)DBNull.Value : valoresLista[5];

                        // mMonto
                        if (string.IsNullOrWhiteSpace(valoresLista[6]))
                            cmd.Parameters["@mMonto"].Value = DBNull.Value;
                        else
                        {
                            decimal mMonto;
                            if (!decimal.TryParse(valoresLista[6], NumberStyles.Any, CultureInfo.InvariantCulture, out mMonto))
                                return $"ERROR: Monto inválido (mMonto): {valoresLista[6]}";
                            cmd.Parameters["@mMonto"].Value = mMonto;
                        }

                        // mMontoSig
                        if (string.IsNullOrWhiteSpace(valoresLista[7]))
                            cmd.Parameters["@mMontoSig"].Value = DBNull.Value;
                        else
                        {
                            decimal mMontoSig;
                            if (!decimal.TryParse(valoresLista[7], NumberStyles.Any, CultureInfo.InvariantCulture, out mMontoSig))
                                return $"ERROR: Monto inválido (mMontoSig): {valoresLista[7]}";
                            cmd.Parameters["@mMontoSig"].Value = mMontoSig;
                        }

                        // cUsuario
                        cmd.Parameters["@cUsuario"].Value = string.IsNullOrWhiteSpace(valoresLista[8]) ? (object)DBNull.Value : valoresLista[8];

                        // dfAlta
                        if (string.IsNullOrWhiteSpace(valoresLista[9]))
                            cmd.Parameters["@dfAlta"].Value = DBNull.Value;
                        else
                        {
                            DateTime dfAlta;
                            if (!DateTime.TryParseExact(valoresLista[9], "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dfAlta))
                                return $"ERROR: Fecha inválida (dfAlta): {valoresLista[9]}";
                            cmd.Parameters["@dfAlta"].Value = dfAlta;
                        }

                        // cTitular
                        cmd.Parameters["@cTitular"].Value = string.IsNullOrWhiteSpace(valoresLista[10]) ? (object)DBNull.Value : valoresLista[10];

                        // cBanco
                        cmd.Parameters["@cBanco"].Value = string.IsNullOrWhiteSpace(valoresLista[11]) ? (object)DBNull.Value : valoresLista[11];

                        // cTpoTarjeta
                        cmd.Parameters["@cTpoTarjeta"].Value = string.IsNullOrWhiteSpace(valoresLista[12]) ? (object)DBNull.Value : valoresLista[12];

                        // tDigitos
                        cmd.Parameters["@tDigitos"].Value = string.IsNullOrWhiteSpace(valoresLista[13]) ? (object)DBNull.Value : valoresLista[13];

                        cmd.ExecuteNonQuery();
                    }
                }

                conn.Close();
                return "OK";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }

        }

        public static int SP_UPD_COBRANZA(int nLlamada, string cSegui, string dFSigLlamada, double nPoliza, double nendoso, double nrecibo)
        {
            try
            {

                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_UPD_COBRANZA", new { nLlamada = nLlamada, cSegui = cSegui, dFSigLlamada = dFSigLlamada, nPoliza = nPoliza, nendoso = nendoso, nrecibo = nrecibo });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_cotizacionRegistrada(int nCotizaID)
        {
            try
            {

                return new DataAccess("PRODUCCION").getDataTable<object>("SP_SEL_PolizaRegistrada", new { nCotizaID = nCotizaID });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_PolizaRegistrada(int nconsecutivo)
        {
            try
            {

                return new DataAccess("PRODUCCION").getDataTable<object>("SP_SEL_PolizaRegistrada", new { nconsecutivo = nconsecutivo });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_reprocesoRegistrado(int nReprocesoId)
        {
            try
            {

                return new DataAccess("PRODUCCION").getDataTable<object>("SP_SEL_reprocesoRegistrado", new { nReprocesoId = nReprocesoId });

            }
            catch (Exception exc)
            {
                throw;
            }
        }
        public static int SP_INS_REGISTRO(int Tipo, string cTel, string cOficina, string cExtension, string cCelular, string cFax, string cRadioID, string cRadio, string cOtro1, string cUsuario, string nCotizaID, string cTpo1, string clada, string npoliza, int nReprocesoId)
        {
            try
            {

                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_INS_REGISTRO", new { Tipo = Tipo, cTel = cTel, cOficina = cOficina, cExtension = cExtension, cCelular = cCelular, cFax = cFax, cRadioID = cRadioID, cRadio = cRadio, cOtro1 = cOtro1, cUsuario = cUsuario, nCotizaID = nCotizaID, cTpo1, clada, npoliza, nReprocesoId = nReprocesoId });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static int SP_UPD_REGISTRO(int Tipo, string strcTel, string strcOficina, string strcExtension, string strcFax, string strcRadioID, string strcRadio, string strcOtro1, string strcusuario, string strnCotizaID, string strcTpo1, string strcLada, string strnPoliza, string nReprocesoId)
        {
            try
            {

                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_UPD_REGISTRO", new { Tipo = Tipo, strcTel = strcTel, strcOficina = strcOficina, strcExtension = strcExtension, strcFax = strcFax, strcRadioID = strcRadioID, strcRadio = strcRadio, strcOtro1 = strcOtro1, strcusuario = strcusuario, strnCotizaID = strnCotizaID, strcTpo1 = strcTpo1, strcLada = strcLada, strnPoliza = strnPoliza, nReprocesoId = nReprocesoId });

            }
            catch (Exception exc)
            {
                throw;
            }
        }



        public static int SP_UPD_POL_ENDOSOS(string cEmail1, string cEmailOtro, long strpoliza, int strEndoso)
        {
            try
            {

                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_UPD_POL_ENDOSOS", new { cEmail1 = cEmail1, cEmailOtro = cEmailOtro, strpoliza = strpoliza, strEndoso = strEndoso });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static int SP_INS_CobranzaSeg(string strpoliza, string strEndoso, string srtrecibo, string strUsuario, string cTexto)
        {
            try
            {

                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_INS_CobranzaSeg", new { strpoliza = strpoliza, strEndoso = strEndoso, srtrecibo = srtrecibo, strUsuario = strUsuario, cTexto = cTexto });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_SEL_GetControlId(double poliza, double endoso, double recibo)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_SEL_GetControlId", new { poliza = poliza, endoso = endoso, recibo = recibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_INS_CobranzaSeguimiento(string strUsuario, int intControlA, string cTexto)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_INS_CobranzaSeguimiento", new { strUsuario = strUsuario, intControlA = intControlA, cTexto = cTexto });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_UPD_POLIZA(string nPoliza, string strPago)
        {
            try
            {

                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_UPD_POLIZA", new { nPoliza = nPoliza, strPago = strPago });

            }
            catch (Exception exc)
            {
                throw;
            }
        }

        public static DataTable SP_INS_DESGLOSES(string strOrigen, long nPoliza, int nendoso, string cNoTarjeta, DateTime dfVigtarjeta, string cCodNegro, decimal mMonto, decimal mMontoSig, string cusuario, DateTime dfAlta, string cTitular, string strCve, string cTpoTarjeta, string cBanco)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_INS_DESGLOSES", new { strOrigen = strOrigen, nPoliza = nPoliza, nendoso = nendoso, cNoTarjeta = cNoTarjeta, dfVigtarjeta = dfVigtarjeta, cCodNegro = cCodNegro, mMonto = mMonto, mMontoSig = mMontoSig, cusuario = cusuario, dfAlta = dfAlta, cTitular = cTitular, strCve = strCve, cTpoTarjeta = cTpoTarjeta, cBanco = cBanco });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_INS_DESGLOSESCOBROUNICO(long nPoliza, double nendoso, double nrecibo, string cNoTarjeta, DateTime dfVigtarjeta, string cCodNegro, decimal mMonto, string cUsuario, DateTime dfAlta, string cTitular, string strClave, string dfCargo, double nFolio, string cTpoTarjeta, string cBanco)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getDataTable<object>("SP_INS_DESGLOSESCOBROUNICO", new { nPoliza = nPoliza, nendoso = nendoso, nrecibo = nrecibo, cNoTarjeta = cNoTarjeta, dfVigtarjeta = dfVigtarjeta, cCodNegro = cCodNegro, mMonto = mMonto, cUsuario = cUsuario, dfAlta = dfAlta, cTitular = cTitular, strClave = strClave, dfCargo = dfCargo, nFolio = nFolio, cTpoTarjeta = cTpoTarjeta, cBanco = cBanco });
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static int SP_UPD_DESGLOSES(string strOrigen, string cTpoTarjeta, string cNoTarjeta, DateTime dfVigtarjeta, string cCodNegro, string cBanco, decimal mMonto, int tipoPago, decimal mMontoSig, string cTitular, int ID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_UPD_DESGLOSES", new { strOrigen = strOrigen, cTpoTarjeta = cTpoTarjeta, cNoTarjeta = cNoTarjeta, dfVigtarjeta = dfVigtarjeta, cCodNegro = cCodNegro, cBanco = cBanco, mMonto = mMonto, tipoPago = tipoPago, mMontoSig = mMontoSig, cTitular = cTitular, ID = ID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_UPD_DESGLOSESCOBROUNICO(string cTpoTarjeta, string cNoTarjeta, DateTime dfVigtarjeta, string cCodNegro, string cBanco, decimal mMonto, int tipoPago, decimal mMontoSig, string cTitular, int ID)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_UPD_DESGLOSESCOBROUNICO", new { cTpoTarjeta = cTpoTarjeta, cNoTarjeta = cNoTarjeta, dfVigtarjeta = dfVigtarjeta, cCodNegro = cCodNegro, cBanco = cBanco, mMonto = mMonto, tipoPago = tipoPago, mMontoSig = mMontoSig, cTitular = cTitular, ID = ID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_DEL_DESGLOSES(string strOrigen, int ID)
        {
            try
            {

                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_DEL_DESGLOSES", new { strOrigen = strOrigen, ID = ID });

            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_DEL_DESGLOSESCOBROUNICO(int ID)
        {
            try
            {

                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_DEL_DESGLOSESCOBROUNICO", new { ID = ID });

            }
            catch (Exception)
            {
                throw;
            }
        }


        public static DataTable SP_INS_DESGLOSES_PAGOSOTROS(string strOrigen, long nPoliza, int nendoso, decimal mMonto, decimal mMontoSig, string cusuario, DateTime dfAlta, int nFormaPagoID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_INS_DESGLOSES_PAGOSOTROS", new { strOrigen = strOrigen, nPoliza = nPoliza, nendoso = nendoso, mMonto = mMonto, mMontoSig = mMontoSig, cusuario = cusuario, dfAlta = dfAlta, nFormaPagoID = nFormaPagoID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_INS_DESGLOSESCOBROUNICO_PAGOSOTROS(long nPoliza, int nendoso, int nrecibo, decimal mMonto, string cusuario, DateTime dfAlta, int nFormaPagoID, DateTime dfCargo, int nFolio)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("SP_INS_DESGLOSESCOBROUNICO_PAGOSOTROS", new { nPoliza = nPoliza, nendoso = nendoso, nrecibo = nrecibo, mMonto = mMonto, cusuario = cusuario, dfAlta = dfAlta, nFormaPagoID = nFormaPagoID, dfCargo = dfCargo, nFolio = nFolio });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_UPD_DESGLOSES_PAGOSOTROS(string strOrigen, decimal mMonto, int tipoPago, decimal mMontoSig, DateTime dfCargo, int ID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getRowsAffected<object>("SP_UPD_DESGLOSES_PAGOSOTROS", new { strOrigen = strOrigen, mMonto = mMonto, tipoPago = tipoPago, mMontoSig = mMontoSig, dfCargo = dfCargo, ID = ID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_UPD_DESGLOSES_PAGOSOTROS_COBROUNICO(decimal mMonto, int tipoPago, decimal mMontoSig, DateTime dfCargo, int ID)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_UPD_DESGLOSES_PAGOSOTROS_COBROUNICO", new { mMonto = mMonto, tipoPago = tipoPago, mMontoSig = mMontoSig, dfCargo = dfCargo, ID = ID });
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static int SP_INS_DesglosePagosXRecibo(long nPoliza, int nendoso, int nrecibo, decimal mMonto, int nFolio)
        {
            try
            {
                return new DataAccess("SEGUIMIENTO").getRowsAffected<object>("SP_INS_DesglosePagosXRecibo", new { nPoliza = nPoliza, nendoso = nendoso, nrecibo = nrecibo, mMonto = mMonto, nFolio = nFolio });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_TpoPagoSoli()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_TpoPagoSoli", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelRadiodifusoras()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_SelRadiodifusoras", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Causas()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_Causas", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static object sp_Sel_Cuentasdeposito()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_Cuentasdeposito", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static object sp_CatMultipagos()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_CatMultipagos", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_InicioProd()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_InicioProd", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_InicioCobranza()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_InicioCobranza", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_FECHA_ACTUAL_SERVIDOR_BD()
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_FECHA_ACTUAL_SERVIDOR_BD", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SeLPagosSoliRev(long nSolicitudid, string strAreaUsua, long nControlid)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("SP_SeLPagosSoliRev", new { nSolicitudid = nSolicitudid, strAreaUsua = strAreaUsua, nControlid = nControlid });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_TarjetaPorReferencia(string referencia)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_TarjetaPorReferencia", new { referencia = referencia });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_SelBcosCobranza()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_SelBcos", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable PRODUCCION_sp_ValidaPefil(string cContreseña)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("PRODUCCION_sp_ValidaPefil", new { cContreseña = cContreseña });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable LeerPagos(double nSolicitudID = 0, double nPoliza = 0, double nEndoso = 0, double nRecibo = 0)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_SUM_MONTO", new { nSolicitudID = nSolicitudID, nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable LeerPagosCierre(double nSolicitudID = 0, double nPoliza = 0, double nEndoso = 0, double nRecibo = 0)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_SUM_MONTO_PAGOS_CIERRE", new { nSolicitudID = nSolicitudID, nPoliza = nPoliza, nEndoso = nEndoso, nRecibo = nRecibo });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable Sp_BuscaSoliTarjeta(long nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_BuscaSoliTarjeta", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable ObtenerTempPagosSolicitud(long nSolicitudID)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_TempPagosSoli", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_EnvioAutomaticoSolicitado(long nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_EnvioAutomaticoSolicitado", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_PagosSoliMonto(long nSolicitudID, float mMonto)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_PagosSoliMonto", new { nSolicitudID = nSolicitudID, mMonto = mMonto });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_Solicitud(long nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_Solicitud", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_BuscaFactura(string nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_BuscaFactura", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_V_Pol_Solic(long nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_V_Pol_Solic", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int sp_Ins_Pago(int npoliza, int nendoso, int nRecibo, int nSolicitudID, decimal nMonto, string strFmaPago, string CTPOPGO, DateTime strdfPago, string strBanco, string NCUENTA, string strReferencia, string strAplicado, DateTime dFCaptura, DateTime strFechaVenTar, DateTime strFecDep, string strComen, string strUsuario, string strAreaUs, string strIntereses, string strCodNegro, string strTpoMulBNXAnt)
        {
            try
            {
                return new DataAccess("COBRANZA").getRowsAffected<object>("sp_Ins_Pago", new
                {
                    npoliza = npoliza,
                    nendoso = nendoso,
                    nRecibo = nRecibo,
                    nSolicitudID = nSolicitudID,
                    nMonto = nMonto
                                                                                            ,
                    strFmaPago = strFmaPago,
                    CTPOPGO = CTPOPGO,
                    strdfPago = strdfPago
                                                                                            ,
                    strBanco = strBanco,
                    NCUENTA = NCUENTA,
                    strReferencia = strReferencia,
                    strAplicado = strAplicado
                                                                                            ,
                    dFCaptura = dFCaptura,
                    strFechaVenTar = strFechaVenTar,
                    strFecDep = strFecDep,
                    strComen = strComen
                                                                                            ,
                    strUsuario = strUsuario,
                    strAreaUs = strAreaUs,
                    strIntereses = strIntereses,
                    strCodNegro = strCodNegro,
                    strTpoMulBNXAnt = strTpoMulBNXAnt
                });
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static int sp_Ins_PagosCierre(int npoliza, int nendoso, int nRecibo, int nSolicitudID, decimal nMonto, string strFmaPago, string CTPOPGO, DateTime strdfPago, string strBanco, string NCUENTA, string strReferencia, string strAplicado, DateTime dFCaptura, DateTime strFechaVenTar, DateTime strFecDep, string strComen, string strUsuario, string strAreaUs, string strIntereses, string strCodNegro, string strTpoMulBNXAnt)
        {
            try
            {
                return new DataAccess("COBRANZA").getRowsAffected<object>("sp_Ins_PagosCierre", new
                {
                    npoliza = npoliza,
                    nendoso = nendoso,
                    nRecibo = nRecibo,
                    nSolicitudID = nSolicitudID,
                    nMonto = nMonto,
                    strFmaPago = strFmaPago,
                    CTPOPGO = CTPOPGO,
                    strdfPago = strdfPago,
                    strBanco = strBanco,
                    NCUENTA = NCUENTA,
                    strReferencia = strReferencia,
                    strAplicado = strAplicado,
                    dFCaptura = dFCaptura,
                    strFechaVenTar = strFechaVenTar,
                    strFecDep = strFecDep,
                    strComen = strComen,
                    strUsuario = strUsuario,
                    strAreaUs = strAreaUs,
                    strIntereses = strIntereses,
                    strCodNegro = strCodNegro,
                    strTpoMulBNXAnt = strTpoMulBNXAnt
                });
            }
            catch (Exception)
            {
                throw;
            }
        }


        public static int sp_Ins_Upd_TempPagosSoli(bool blnAlta, long npoliza, int nendoso, int nRecibo, int nSolicitudID, decimal nMonto, string strFmaPago, string CTPOPGO, DateTime strdfPago, string strBanco, string NCUENTA, string strReferencia, string strAplicado, DateTime dFCaptura, DateTime strFechaVenTar, DateTime strFecDep, string strComen, string strUsuario, string strAreaUs, string strCodNegro, string strIntereses, string csolmult, string csolBNX, string csolsantader, string csolAEX, string csolBCM, string cTpoTarjeta)
        {
            try
            {
                return new DataAccess("COBRANZA").getRowsAffected<object>("sp_Ins_Upd_TempPagosSoli", new
                {
                    blnAlta = blnAlta,
                    npoliza = npoliza,
                    nendoso = nendoso,
                    nRecibo = nRecibo,
                    nSolicitudID = nSolicitudID,
                    nMonto = nMonto,
                    strFmaPago = strFmaPago,
                    CTPOPGO = CTPOPGO,
                    strdfPago = strdfPago,
                    strBanco = strBanco,
                    NCUENTA = NCUENTA,
                    strReferencia = strReferencia,
                    strAplicado = strAplicado,
                    dFCaptura = dFCaptura,
                    strFechaVenTar = strFechaVenTar,
                    strFecDep = strFecDep,
                    strComen = strComen,
                    strUsuario = strUsuario,
                    strAreaUs = strAreaUs,
                    strCodNegro = strCodNegro,
                    strIntereses = strIntereses,
                    csolmult = csolmult,
                    csolBNX = csolBNX,
                    csolsantader = csolsantader,
                    csolAEX = csolAEX,
                    csolBCM = csolBCM,
                    cTpoTarjeta = cTpoTarjeta
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int sp_Upd_Solicitudes(bool blnAutorizacion, string strTipoAutorizacion, string strRefAutorizacion, string strFecHoraAuto, string strEstatusAuto, long nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getRowsAffected<object>("sp_Upd_Solicitudes", new { blnAutorizacion = blnAutorizacion, strTipoAutorizacion = strTipoAutorizacion, strRefAutorizacion = strRefAutorizacion, strFecHoraAuto = strFecHoraAuto, strEstatusAuto, nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int sp_Upd_DTCaja_Solicitudes(DateTime dtfecant, long nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getRowsAffected<object>("sp_Upd_DTCaja_Solicitudes", new { dtfecant = dtfecant, nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int sp_Ins_Cobranza_Pagos(long nPoliza, int nEndoso, int nRecibo, int nSolicitudID, decimal nMonto, string strFmaPago, string CTPOPGO, string strBanco, string NCUENTA, string strReferencia, DateTime strFechaVenTar, string strComen, string strAreaUs, string strUsuario, string strIntereses, string strCodNegro, string strTpoMulBNX, string origenRastreo)
        {
            try
            {
                return new DataAccess("COBRANZA").getRowsAffected<object>("sp_Ins_Cobranza_Pagos", new
                {
                    nPoliza = nPoliza,
                    nEndoso = nEndoso,
                    nRecibo = nRecibo,
                    nSolicitudID = nSolicitudID,
                    nMonto = nMonto,
                    strFmaPago = strFmaPago,
                    CTPOPGO = CTPOPGO,
                    strBanco = strBanco,
                    NCUENTA = NCUENTA,
                    strReferencia = strReferencia,
                    strFechaVenTar = strFechaVenTar,
                    strComen = strComen,
                    strAreaUs = strAreaUs,
                    strUsuario = strUsuario,
                    strIntereses = strIntereses,
                    strCodNegro = strCodNegro,
                    strTpoMulBNX = strTpoMulBNX,
                    origenRastreo = origenRastreo
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_PolizaBySolicitudID(int nSolicitudID)
        {
            try
            {
                return new DataAccess("PRODUCCION").getDataTable<object>("sp_Sel_PolizaBySolicitudID", new { nSolicitudID = nSolicitudID });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static string sp_Sel_FechaCierreMin()
        {
            try
            {
                DataTable DTResult = new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_FechaCierreMin", null);
                return DTResult.Rows.Count > 0 ? DTResult.Rows[0][0].ToString() : string.Empty;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable SP_SelSaldoRecibo(long npoliza, int nEndoso, int nRecibo, int nSolicitud)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_PolizaBySolicitudID", new { npoliza = npoliza, nEndoso = nEndoso, nRecibo = nRecibo, nSolicitudID = nSolicitud });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_DesglosePagosRenovacion(long nPoliza, int? nFormaPagoid = -1)
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_DesglosePagosRenovacion", new { nPoliza = nPoliza, nFormaPagoid = nFormaPagoid == -1 ? null : nFormaPagoid });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable sp_Sel_TpoPago()
        {
            try
            {
                return new DataAccess("COBRANZA").getDataTable<object>("sp_Sel_TpoPago", null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int SP_GETnSolicitudID(long nPoliza, int nEndoso)
        {
            try
            {
                DataTable DTResult = new DataAccess("PRODUCCION").getDataTable<object>("SP_GETnSolicitudID", new { nPoliza = nPoliza, nEndoso = nEndoso });
                return Convert.ToInt32(DTResult.Rows[0][0]);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<resp_SP_SEL_CONSULTASCOBRANZA>  SP_SEL_CONSULTASCOBRANZA(DateTime FechaInicio, DateTime FechaFin)
        {
            try
            {
                return  new DataAccess("SEGUIMIENTO").getDataTableToList<resp_SP_SEL_CONSULTASCOBRANZA, object>("SP_SEL_CONSULTASCOBRANZA", new { FechaInicio = FechaInicio, FechaFin = FechaFin });
            }
            catch (Exception)
            {
                throw;
            }
        }


    }

}