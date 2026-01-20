//             @      @
//     / \     { _____}      / \
//   /  |  \___/*******\___/  |  \
//  (   D  /   ~   '   ~   \  L   )
//   \  |  |   0       0   |  |  /
//     \   |       A       |   /
//       \__    _______    __/
//          \_____________/
//    _-------*         *-------_
//   /  /---      Code     ---\  \
// /  /     (  Generator  )     \  \
//{  (     (    Gremlin!   )     )  }
// \  \    |               |    /  /
//   \  \  |               |  /  /
//    **** |               | ****
//   //|\\  \_____________/  //|\\
//   *         '*** ***'         *
//  ***.       .*** ***.       .***
//  '*************' '*************'

using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace SLS.Common.DTO.Dispatch;

[Serializable]
[DataContract(IsReference = true)]
public class OrderDTO
{
  #region --- Base --------------------------------------------------------

  [DataMember]
  [Column("ID")]
  public long Id { get; set; }

  [DataMember]
  [Column("Version")]
  public long Version { get; set; }
  public long? Company_ID { get; set; }
  public long? Subsidiary_ID { get; set; }
  public long? Department_ID { get; set; }
  public long? FiscalYear_ID { get; set; }
  public long? Division_ID { get; set; }
  public long? User_ID { get; set; }

  #endregion

  #region --- Properties --------------------------------------------------

  [DataMember]
  [Column("DocumentID")]
  public virtual string? DocumentID { get; set; }

  [DataMember]
  [Column("Distance")]
  public virtual double? Distance { get; set; }

  [DataMember]
  [Column("TollKm")]
  public virtual double? TollKm { get; set; }

  [DataMember]
  [Column("TollFee")]
  public virtual double? TollFee { get; set; }

  [DataMember]
  [Column("LoadingDate")]
  public virtual DateTime LoadingDate { get; set; }

  [DataMember]
  [Column("LoadingTimeFrom")]
  public virtual DateTime LoadingTimeFrom { get; set; }

  [DataMember]
  [Column("LoadingTimeTo")]
  public virtual DateTime LoadingTimeTo { get; set; }

  [DataMember]
  [Column("UnloadingDate")]
  public virtual DateTime UnloadingDate { get; set; }

  [DataMember]
  [Column("UnloadingTimeFrom")]
  public virtual DateTime UnloadingTimeFrom { get; set; }

  [DataMember]
  [Column("UnloadingTimeTo")]
  public virtual DateTime UnloadingTimeTo { get; set; }

  [DataMember]
  [Column("Notes")]
  public virtual string? Notes { get; set; }

  [DataMember]
  [Column("WeightGross")]
  public virtual double? WeightGross { get; set; }

  [DataMember]
  [Column("WeightNet")]
  public virtual double? WeightNet { get; set; }

  [DataMember]
  [Column("WeightFreight")]
  public virtual double? WeightFreight { get; set; }

  [DataMember]
  [Column("ExternalOrderNr")]
  public virtual string? ExternalOrderNr { get; set; }

  [DataMember]
  [Column("Direction")]
  public virtual string? Direction { get; set; }

  [DataMember]
  [Column("Volume")]
  public virtual double? Volume { get; set; }

  [DataMember]
  [Column("Cost")]
  public virtual double? Cost { get; set; }

  [DataMember]
  [Column("Tag")]
  public virtual string? Tag { get; set; }

  [DataMember]
  [Column("AllInclusivePrice")]
  public virtual double? AllInclusivePrice { get; set; }

  [DataMember]
  [Column("TimeSpan")]
  public virtual double? TimeSpan { get; set; }

  [DataMember]
  [Column("Optional_1")]
  public virtual string? Optional_1 { get; set; }

  [DataMember]
  [Column("Optional_2")]
  public virtual string? Optional_2 { get; set; }

  [DataMember]
  [Column("Optional_3")]
  public virtual string? Optional_3 { get; set; }

  [DataMember]
  [Column("Optional_4")]
  public virtual string? Optional_4 { get; set; }

  [DataMember]
  [Column("Optional_5")]
  public virtual string? Optional_5 { get; set; }

  [DataMember]
  [Column("CreatedDate")]
  public virtual DateTime CreatedDate { get; set; }

  [DataMember]
  [Column("Quantity")]
  public virtual double? Quantity { get; set; }

  [DataMember]
  [Column("Loadingmeters")]
  public virtual double? Loadingmeters { get; set; }

  [DataMember]
  [Column("ValueOfGoods")]
  public virtual double? ValueOfGoods { get; set; }

  [DataMember]
  [Column("TollFeeIncluded")]
  public virtual bool TollFeeIncluded { get; set; }

  [DataMember]
  [Column("CurrencyGrossPrice")]
  public virtual double CurrencyGrossPrice { get; set; }

  [DataMember]
  [Column("PackagingQuantity")]
  public virtual double? PackagingQuantity { get; set; }

  [DataMember]
  [Column("IsLoadingAddressFromLQAccount")]
  public virtual bool IsLoadingAddressFromLQAccount { get; set; }

  [DataMember]
  [Column("IsSenderFromLQAccount")]
  public virtual bool IsSenderFromLQAccount { get; set; }

  [DataMember]
  [Column("IsOrdererFromLQAccount")]
  public virtual bool IsOrdererFromLQAccount { get; set; }

  [DataMember]
  [Column("IsUnloadingAddressOnLQAccount")]
  public virtual bool IsUnloadingAddressOnLQAccount { get; set; }

  [DataMember]
  [Column("IsConsigneeOnLQAccount")]
  public virtual bool IsConsigneeOnLQAccount { get; set; }

  [DataMember]
  [Column("Ist_Volume")]
  public virtual double? Ist_Volume { get; set; }

  [DataMember]
  [Column("Ist_PackagingQuantity")]
  public virtual double? Ist_PackagingQuantity { get; set; }

  [DataMember]
  [Column("Ist_Loadingmeters")]
  public virtual double? Ist_Loadingmeters { get; set; }

  [DataMember]
  [Column("Ist_WeightFreight")]
  public virtual double? Ist_WeightFreight { get; set; }

  [DataMember]
  [Column("Ist_Quantity")]
  public virtual double? Ist_Quantity { get; set; }

  [DataMember]
  [Column("LQBooking")]
  public virtual bool LQBooking { get; set; }

  [DataMember]
  [Column("IsLoadingDateFix")]
  public virtual bool IsLoadingDateFix { get; set; }

  [DataMember]
  [Column("IsUnLoadingDateFix")]
  public virtual bool IsUnLoadingDateFix { get; set; }

  [DataMember]
  [Column("Expense")]
  public virtual double Expense { get; set; }

  [DataMember]
  [Column("Express")]
  public virtual bool Express { get; set; }

  [DataMember]
  [Column("GoodsCashOnDelivery")]
  public virtual double? GoodsCashOnDelivery { get; set; }

  [DataMember]
  [Column("ChargeCashOnDelivery")]
  public virtual double? ChargeCashOnDelivery { get; set; }

  [DataMember]
  [Column("DispoStoringPlaces")]
  public virtual double? DispoStoringPlaces { get; set; }

  [DataMember]
  [Column("HomeNetPrice")]
  public virtual double HomeNetPrice { get; set; }

  [DataMember]
  [Column("IsHazardOrder")]
  public virtual bool? IsHazardOrder { get; set; }

  [DataMember]
  [Column("HazardPoints")]
  public virtual int? HazardPoints { get; set; }

  [DataMember]
  [Column("HomeGrossPrice")]
  public virtual double HomeGrossPrice { get; set; }

  [DataMember]
  [Column("CurrencyNetPrice")]
  public virtual double CurrencyNetPrice { get; set; }

  [DataMember]
  [Column("InvoicedNetPrice")]
  public virtual double InvoicedNetPrice { get; set; }

  [DataMember]
  [Column("InvoicedGrossPrice")]
  public virtual double InvoicedGrossPrice { get; set; }

  [DataMember]
  [Column("PricePerLiter")]
  public virtual double? PricePerLiter { get; set; }

  [DataMember]
  [Column("PricePerKg")]
  public virtual double? PricePerKg { get; set; }

  [DataMember]
  [Column("PricePerPart")]
  public virtual double? PricePerPart { get; set; }

  [DataMember]
  [Column("PricePerMeter")]
  public virtual double? PricePerMeter { get; set; }

  [DataMember]
  [Column("PricePerStorageUnit")]
  public virtual double? PricePerStorageUnit { get; set; }

  [DataMember]
  [Column("NeutralCollection")]
  public virtual bool? NeutralCollection { get; set; }

  [DataMember]
  [Column("NeutralDelivery")]
  public virtual bool? NeutralDelivery { get; set; }

  [DataMember]
  [Column("PartnerOrderNr")]
  public virtual string? PartnerOrderNr { get; set; }

  [DataMember]
  [Column("UseConditions")]
  public virtual bool UseConditions { get; set; }

  [DataMember]
  [Column("Optional_6")]
  public virtual string? Optional_6 { get; set; }

  [DataMember]
  [Column("Optional_7")]
  public virtual string? Optional_7 { get; set; }

  [DataMember]
  [Column("Optional_8")]
  public virtual string? Optional_8 { get; set; }

  [DataMember]
  [Column("Optional_9")]
  public virtual string? Optional_9 { get; set; }

  [DataMember]
  [Column("Optional_10")]
  public virtual string? Optional_10 { get; set; }

  [DataMember]
  [Column("Optional_Number_1")]
  public virtual long? Optional_Number_1 { get; set; }

  [DataMember]
  [Column("Optional_Number_2")]
  public virtual long? Optional_Number_2 { get; set; }

  [DataMember]
  [Column("Optional_Number_3")]
  public virtual long? Optional_Number_3 { get; set; }

  [DataMember]
  [Column("Optional_Number_4")]
  public virtual long? Optional_Number_4 { get; set; }

  [DataMember]
  [Column("Optional_Number_5")]
  public virtual long? Optional_Number_5 { get; set; }

  [DataMember]
  [Column("Revenue")]
  public virtual double Revenue { get; set; }

  [DataMember]
  [Column("AdviseDelivery")]
  public virtual bool? AdviseDelivery { get; set; }

  [DataMember]
  [Column("RoutingIsFix")]
  public virtual bool? RoutingIsFix { get; set; }

  [DataMember]
  [Column("InsuranceIncluded")]
  public virtual bool? InsuranceIncluded { get; set; }

  [DataMember]
  [Column("QuotationValidTill")]
  public virtual DateTime? QuotationValidTill { get; set; }

  [DataMember]
  [Column("TagRTF")]
  public virtual string? TagRTF { get; set; }

  [DataMember]
  [Column("IST_DispoStoringPlaces")]
  public virtual double? IST_DispoStoringPlaces { get; set; }

  [DataMember]
  [Column("UsePriceFromQuotation")]
  public virtual bool? UsePriceFromQuotation { get; set; }

  [DataMember]
  [Column("CollectiveOrderPosition")]
  public virtual int CollectiveOrderPosition { get; set; }

  [DataMember]
  [Column("Optional_Bool_1")]
  public virtual bool? Optional_Bool_1 { get; set; }

  [DataMember]
  [Column("Optional_Bool_2")]
  public virtual bool? Optional_Bool_2 { get; set; }

  [DataMember]
  [Column("Optional_Bool_3")]
  public virtual bool? Optional_Bool_3 { get; set; }

  [DataMember]
  [Column("Optional_Bool_4")]
  public virtual bool? Optional_Bool_4 { get; set; }

  [DataMember]
  [Column("Optional_Bool_5")]
  public virtual bool? Optional_Bool_5 { get; set; }

  [DataMember]
  [Column("Optional_Bool_6")]
  public virtual bool? Optional_Bool_6 { get; set; }

  [DataMember]
  [Column("Optional_Bool_7")]
  public virtual bool? Optional_Bool_7 { get; set; }

  [DataMember]
  [Column("Optional_Bool_8")]
  public virtual bool? Optional_Bool_8 { get; set; }

  [DataMember]
  [Column("Optional_Bool_9")]
  public virtual bool? Optional_Bool_9 { get; set; }

  [DataMember]
  [Column("Optional_Bool_10")]
  public virtual bool? Optional_Bool_10 { get; set; }

  [DataMember]
  [Column("Ist_WeightGross")]
  public virtual double? Ist_WeightGross { get; set; }

  [DataMember]
  [Column("Ist_WeightNet")]
  public virtual double? Ist_WeightNet { get; set; }

  [DataMember]
  [Column("Discount")]
  public virtual double? Discount { get; set; }

  [DataMember]
  [Column("DistanceToBorder")]
  public virtual double? DistanceToBorder { get; set; }

  [DataMember]
  [Column("DistanceFromBorder")]
  public virtual double? DistanceFromBorder { get; set; }

  [DataMember]
  [Column("Ist_LoadingEquipmentQuantity")]
  public virtual long? Ist_LoadingEquipmentQuantity { get; set; }

  [DataMember]
  [Column("LoadingEquipmentQuantity")]
  public virtual long? LoadingEquipmentQuantity { get; set; }

  [DataMember]
  [Column("DispoStatusText")]
  public virtual string? DispoStatusText { get; set; }

  [DataMember]
  [Column("SquareMeters")]
  public virtual double? SquareMeters { get; set; }

  [DataMember]
  [Column("Ist_SquareMeters")]
  public virtual double? Ist_SquareMeters { get; set; }

  [DataMember]
  [Column("CurrencyNetPriceCreditor")]
  public virtual double CurrencyNetPriceCreditor { get; set; }

  [DataMember]
  [Column("CurrencyGrossPriceCreditor")]
  public virtual double CurrencyGrossPriceCreditor { get; set; }

  [DataMember]
  [Column("HomeNetPriceCreditor")]
  public virtual double HomeNetPriceCreditor { get; set; }

  [DataMember]
  [Column("HomeGrossPriceCreditor")]
  public virtual double HomeGrossPriceCreditor { get; set; }

  [DataMember]
  [Column("InvoicedNetPriceCreditor")]
  public virtual double InvoicedNetPriceCreditor { get; set; }

  [DataMember]
  [Column("InvoicedGrossPriceCreditor")]
  public virtual double InvoicedGrossPriceCreditor { get; set; }

  [DataMember]
  [Column("DistribtionFactor")]
  public virtual double DistribtionFactor { get; set; }

  #endregion
}