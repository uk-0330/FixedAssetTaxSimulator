using System.Windows.Input;
using FixedAssetTaxSimulator.Application.Models;
using FixedAssetTaxSimulator.Domain.Entities;
using FixedAssetTaxSimulator.Wpf.Commands;

namespace FixedAssetTaxSimulator.Wpf.ViewModels;

/// <summary>
/// TaxSettingEditWindowの入力状態と保存処理を管理する。
/// </summary>
public sealed class TaxSettingEditWindowVM : ViewModelBase
{
    private readonly ISessionModel _sessionModel;

    private int _taxSettingId;
    private string _municipalityName = string.Empty;
    private int _fiscalYear;
    private decimal _fixedAssetTaxRate;
    private decimal _cityPlanningTaxRate;
    private long _landExemptionPoint;
    private long _houseExemptionPoint;
    private long _depreciableExemptionPoint;
    private int _taxBaseRoundingUnit;
    private int _taxAmountRoundingUnit;
    private decimal _smallResidentialFixedRate;
    private decimal _smallResidentialCityRate;
    private decimal _generalResidentialFixedRate;
    private decimal _generalResidentialCityRate;
    private decimal _depreciableMinimumRate;
    private string? _note;
    private string _message = string.Empty;

    /// <summary>
    /// Windowを閉じることを要求する。
    /// </summary>
    public event Action<bool?>? CloseRequested;

    public IReadOnlyList<int> TaxBaseRoundingUnitOptions { get; } = new[] { 100, 1000, 10000 };

    public IReadOnlyList<int> TaxAmountRoundingUnitOptions { get; } = new[] { 10, 100, 1000 };

    public ICommand SaveCommand { get; }

    public ICommand CloseCommand { get; }

    public int TaxSettingId
    {
        get => _taxSettingId;
        set
        {
            if (_taxSettingId == value)
            {
                return;
            }

            _taxSettingId = value;
            OnPropertyChanged();
        }
    }

    public string MunicipalityName
    {
        get => _municipalityName;
        set
        {
            if (_municipalityName == value)
            {
                return;
            }

            _municipalityName = value;
            OnPropertyChanged();
        }
    }

    public int FiscalYear
    {
        get => _fiscalYear;
        set
        {
            if (_fiscalYear == value)
            {
                return;
            }

            _fiscalYear = value;
            OnPropertyChanged();
        }
    }

    public decimal FixedAssetTaxRate
    {
        get => _fixedAssetTaxRate;
        set
        {
            if (_fixedAssetTaxRate == value)
            {
                return;
            }

            _fixedAssetTaxRate = value;
            OnPropertyChanged();
        }
    }

    public decimal CityPlanningTaxRate
    {
        get => _cityPlanningTaxRate;
        set
        {
            if (_cityPlanningTaxRate == value)
            {
                return;
            }

            _cityPlanningTaxRate = value;
            OnPropertyChanged();
        }
    }

    public long LandExemptionPoint
    {
        get => _landExemptionPoint;
        set
        {
            if (_landExemptionPoint == value)
            {
                return;
            }

            _landExemptionPoint = value;
            OnPropertyChanged();
        }
    }

    public long HouseExemptionPoint
    {
        get => _houseExemptionPoint;
        set
        {
            if (_houseExemptionPoint == value)
            {
                return;
            }

            _houseExemptionPoint = value;
            OnPropertyChanged();
        }
    }

    public long DepreciableExemptionPoint
    {
        get => _depreciableExemptionPoint;
        set
        {
            if (_depreciableExemptionPoint == value)
            {
                return;
            }

            _depreciableExemptionPoint = value;
            OnPropertyChanged();
        }
    }

    public int TaxBaseRoundingUnit
    {
        get => _taxBaseRoundingUnit;
        set
        {
            if (_taxBaseRoundingUnit == value)
            {
                return;
            }

            _taxBaseRoundingUnit = value;
            OnPropertyChanged();
        }
    }

    public int TaxAmountRoundingUnit
    {
        get => _taxAmountRoundingUnit;
        set
        {
            if (_taxAmountRoundingUnit == value)
            {
                return;
            }

            _taxAmountRoundingUnit = value;
            OnPropertyChanged();
        }
    }

    public decimal SmallResidentialFixedRate
    {
        get => _smallResidentialFixedRate;
        set
        {
            if (_smallResidentialFixedRate == value)
            {
                return;
            }

            _smallResidentialFixedRate = value;
            OnPropertyChanged();
        }
    }

    public decimal SmallResidentialCityRate
    {
        get => _smallResidentialCityRate;
        set
        {
            if (_smallResidentialCityRate == value)
            {
                return;
            }

            _smallResidentialCityRate = value;
            OnPropertyChanged();
        }
    }

    public decimal GeneralResidentialFixedRate
    {
        get => _generalResidentialFixedRate;
        set
        {
            if (_generalResidentialFixedRate == value)
            {
                return;
            }

            _generalResidentialFixedRate = value;
            OnPropertyChanged();
        }
    }

    public decimal GeneralResidentialCityRate
    {
        get => _generalResidentialCityRate;
        set
        {
            if (_generalResidentialCityRate == value)
            {
                return;
            }

            _generalResidentialCityRate = value;
            OnPropertyChanged();
        }
    }

    public decimal DepreciableMinimumRate
    {
        get => _depreciableMinimumRate;
        set
        {
            if (_depreciableMinimumRate == value)
            {
                return;
            }

            _depreciableMinimumRate = value;
            OnPropertyChanged();
        }
    }

    public string? Note
    {
        get => _note;
        set
        {
            if (_note == value)
            {
                return;
            }

            _note = value;
            OnPropertyChanged();
        }
    }

    public string Message
    {
        get => _message;
        private set
        {
            if (_message == value)
            {
                return;
            }

            _message = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// TaxSettingEditWindowVMを生成する。
    /// </summary>
    public TaxSettingEditWindowVM(ISessionModel sessionModel)
    {
        _sessionModel = sessionModel;

        SaveCommand = new RelayCommand(parameter => SaveTaxSetting());
        CloseCommand = new RelayCommand(parameter => CloseRequested?.Invoke(false));
    }

    /// <summary>
    /// 税設定を読み込み、入力状態へ反映する。
    /// </summary>
    public void LoadTaxSetting()
    {
        var taxSetting = _sessionModel.GetTaxSetting();

        if (taxSetting is null)
        {
            SetDefaultValues();
            return;
        }

        Apply(taxSetting);
    }

    /// <summary>
    /// 税設定を保存する。
    /// </summary>
    private void SaveTaxSetting()
    {
        if (!Validate())
        {
            return;
        }

        var taxSetting = new TaxSetting(
            taxSettingId: TaxSettingId,
            municipalityName: MunicipalityName.Trim(),
            fiscalYear: FiscalYear,
            fixedAssetTaxRate: FixedAssetTaxRate,
            cityPlanningTaxRate: CityPlanningTaxRate,
            landExemptionPoint: LandExemptionPoint,
            houseExemptionPoint: HouseExemptionPoint,
            depreciableExemptionPoint: DepreciableExemptionPoint,
            taxBaseRoundingUnit: TaxBaseRoundingUnit,
            taxAmountRoundingUnit: TaxAmountRoundingUnit,
            smallResidentialFixedRate: SmallResidentialFixedRate,
            smallResidentialCityRate: SmallResidentialCityRate,
            generalResidentialFixedRate: GeneralResidentialFixedRate,
            generalResidentialCityRate: GeneralResidentialCityRate,
            depreciableMinimumRate: DepreciableMinimumRate,
            note: Note
        );

        try
        {
            _sessionModel.SaveTaxSetting(taxSetting);
            CloseRequested?.Invoke(true);
        }
        catch (Exception ex)
        {
            Message = $"保存に失敗しました。{ex.Message}";
        }
    }

    /// <summary>
    /// 入力値を検証する。
    /// </summary>
    private bool Validate()
    {
        if (string.IsNullOrWhiteSpace(MunicipalityName))
        {
            Message = "自治体名を入力してください。";
            return false;
        }

        if (FiscalYear <= 0)
        {
            Message = "課税年度を入力してください。";
            return false;
        }

        if (FixedAssetTaxRate < 0 || CityPlanningTaxRate < 0)
        {
            Message = "税率には0以上の値を入力してください。";
            return false;
        }

        if (LandExemptionPoint < 0 ||
            HouseExemptionPoint < 0 ||
            DepreciableExemptionPoint < 0)
        {
            Message = "免税点には0以上の値を入力してください。";
            return false;
        }

        if (TaxBaseRoundingUnit <= 0 || TaxAmountRoundingUnit <= 0)
        {
            Message = "端数処理単位を選択してください。";
            return false;
        }

        Message = string.Empty;
        return true;
    }

    /// <summary>
    /// 税設定を入力状態へ反映する。
    /// </summary>
    private void Apply(TaxSetting taxSetting)
    {
        TaxSettingId = taxSetting.TaxSettingId;
        MunicipalityName = taxSetting.MunicipalityName;
        FiscalYear = taxSetting.FiscalYear;
        FixedAssetTaxRate = taxSetting.FixedAssetTaxRate;
        CityPlanningTaxRate = taxSetting.CityPlanningTaxRate;
        LandExemptionPoint = taxSetting.LandExemptionPoint;
        HouseExemptionPoint = taxSetting.HouseExemptionPoint;
        DepreciableExemptionPoint = taxSetting.DepreciableExemptionPoint;
        TaxBaseRoundingUnit = taxSetting.TaxBaseRoundingUnit;
        TaxAmountRoundingUnit = taxSetting.TaxAmountRoundingUnit;
        SmallResidentialFixedRate = taxSetting.SmallResidentialFixedRate;
        SmallResidentialCityRate = taxSetting.SmallResidentialCityRate;
        GeneralResidentialFixedRate = taxSetting.GeneralResidentialFixedRate;
        GeneralResidentialCityRate = taxSetting.GeneralResidentialCityRate;
        DepreciableMinimumRate = taxSetting.DepreciableMinimumRate;
        Note = taxSetting.Note;
        Message = string.Empty;
    }

    /// <summary>
    /// 入力初期値を設定する。
    /// </summary>
    private void SetDefaultValues()
    {
        TaxSettingId = 0;
        MunicipalityName = string.Empty;
        FiscalYear = DateTime.Today.Year;
        FixedAssetTaxRate = 0.014m;
        CityPlanningTaxRate = 0.003m;
        LandExemptionPoint = 300000;
        HouseExemptionPoint = 200000;
        DepreciableExemptionPoint = 1500000;
        TaxBaseRoundingUnit = 1000;
        TaxAmountRoundingUnit = 100;
        SmallResidentialFixedRate = 0.1666667m;
        SmallResidentialCityRate = 0.3333333m;
        GeneralResidentialFixedRate = 0.3333333m;
        GeneralResidentialCityRate = 0.6666667m;
        DepreciableMinimumRate = 0.05m;
        Note = null;
        Message = "税設定を新規作成します。";
    }
}