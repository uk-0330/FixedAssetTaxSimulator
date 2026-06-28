using System.Windows.Input;
using FixedAssetTaxSimulator.Application.Models;
using FixedAssetTaxSimulator.Domain.Entities;
using FixedAssetTaxSimulator.Wpf.Commands;

namespace FixedAssetTaxSimulator.Wpf.ViewModels;

/// <summary>
/// TaxSettingDisplayWindowの表示状態と操作を管理する。
/// </summary>
public sealed class TaxSettingDisplayWindowVM : ViewModelBase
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
    /// 税設定編集Windowの表示を要求する。
    /// </summary>
    public event Action? EditRequested;

    /// <summary>
    /// Windowを閉じることを要求する。
    /// </summary>
    public event Action? CloseRequested;

    /// <summary>
    /// 編集Command。
    /// </summary>
    public ICommand EditCommand { get; }

    /// <summary>
    /// 閉じるCommand。
    /// </summary>
    public ICommand CloseCommand { get; }

    public int TaxSettingId
    {
        get => _taxSettingId;
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
        private set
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
    /// TaxSettingDisplayWindowVMを生成する。
    /// </summary>
    public TaxSettingDisplayWindowVM(ISessionModel sessionModel)
    {
        _sessionModel = sessionModel;

        EditCommand = new RelayCommand(parameter => EditRequested?.Invoke());
        CloseCommand = new RelayCommand(parameter => CloseRequested?.Invoke());
    }

    /// <summary>
    /// 税設定を読み込み、表示状態へ反映する。
    /// </summary>
    public void LoadTaxSetting()
    {
        var taxSetting = _sessionModel.GetTaxSetting();

        if (taxSetting is null)
        {
            Clear();
            Message = "税設定が登録されていません。";
            return;
        }

        Apply(taxSetting);
        Message = string.Empty;
    }

    /// <summary>
    /// 税設定を表示状態へ反映する。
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
    }

    /// <summary>
    /// 表示状態を空にする。
    /// </summary>
    private void Clear()
    {
        TaxSettingId = 0;
        MunicipalityName = string.Empty;
        FiscalYear = 0;
        FixedAssetTaxRate = 0m;
        CityPlanningTaxRate = 0m;
        LandExemptionPoint = 0;
        HouseExemptionPoint = 0;
        DepreciableExemptionPoint = 0;
        TaxBaseRoundingUnit = 0;
        TaxAmountRoundingUnit = 0;
        SmallResidentialFixedRate = 0m;
        SmallResidentialCityRate = 0m;
        GeneralResidentialFixedRate = 0m;
        GeneralResidentialCityRate = 0m;
        DepreciableMinimumRate = 0m;
        Note = null;
    }
}