using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class CNPJ3DApiManager : MonoBehaviour
{
    [Header("API Settings")]
    [SerializeField] private string baseUrl = "https://processamento.cnpj3d.com.br/";
    [SerializeField] private string apiKey = "e1644fbaaeba3a9b558af32765e7c6f1068ffa3b3127fe9a0b533a3b1b4d732b";
    
    public TMP_Text companyName_Board;

    [Header("User Data")]
    public string CNPJ3D_UID;
    public int idEquipe;
    public int idSala;

    [Header("Fetched Values")]
    public string companyName;
    public int coins;
    
    public static CNPJ3DApiManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Invoke("GetCoins", 1);
    }

    /* ---------------- SET USER DATA ---------------- */
    public void setUID(string uid, int equipe, int sala)
    {
        CNPJ3D_UID = uid;
        idEquipe = equipe;
        idSala = sala;
    }

    /* ---------------- GET COMPANY NAME ---------------- */
    public void GetCompanyName()
    {
        string url =
            $"{baseUrl}CNPJ3DAPI.IGS?getNomeEmpresa=true&idEquipe={idEquipe}&idSala={idSala}&CNPJ3D_UID={CNPJ3D_UID}";
        Debug.Log("Company Name URL  " + url);

        StartCoroutine(GetCompanyNameRequest(url));
    }

    private IEnumerator GetCompanyNameRequest(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("x-api-key", apiKey);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            LogError("GetCompanyName", request);
            yield break;
        }

        var response =
            JsonUtility.FromJson<ApiResponseWrapper<CompanyData>>(request.downloadHandler.text);

        if (response.apiResponse.success)
        {
            companyName = response.apiResponse.data.nome;
            Debug.Log($"✅ Company Name: {companyName}");

            if(companyName   !="" || companyName != null)
            {
                companyName_Board.text = companyName;
            }
        }
        else
        {
            Debug.LogError(response.apiResponse.error);
        }
    }

    /* ---------------- GET COINS ---------------- */
    public void GetCoins()
    {
        string url =
            $"{baseUrl}CNPJ3DAPI.IGS?getCoins=true&CNPJ3D_UID={CNPJ3D_UID}";

        StartCoroutine(GetCoinsRequest(url));
    }

    private IEnumerator GetCoinsRequest(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("x-api-key", apiKey);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            LogError("GetCoins", request);
            yield break;
        }

        var response =
            JsonUtility.FromJson<ApiResponseWrapper<CoinsData>>(request.downloadHandler.text);

        if (response.apiResponse.success)
        {
            coins = response.apiResponse.data.coinsCnpj3d;
            Debug.Log($"✅ Coins: {coins}");

            CoinTracker.Instance.counter = coins;
            // Example:
            // CoinTracker.Instance.counter = coins;
        }
        else
        {
            Debug.LogError(response.apiResponse.error);
        }
    }

    /* ---------------- SAVE COINS ---------------- */
    public void SaveCoins(int newCoins)
    {
        string url =
            $"{baseUrl}CNPJ3DAPI.IGS?saveCoins=true&CNPJ3D_UID={CNPJ3D_UID}&Coins={newCoins}";

        StartCoroutine(SaveCoinsRequest(url));
    }

    private IEnumerator SaveCoinsRequest(string url)
    {
        UnityWebRequest request = UnityWebRequest.Post(url, "");
        request.SetRequestHeader("x-api-key", apiKey);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            LogError("SaveCoins", request);
            yield break;
        }

        var response =
            JsonUtility.FromJson<ApiResponseWrapper<CoinsData>>(request.downloadHandler.text);

        if (response.apiResponse.success)
        {
            coins = response.apiResponse.data.coinsCnpj3d;
            Debug.Log($"✅ Coins Saved: {coins}");
        }
        else
        {
            Debug.LogError(response.apiResponse.error);
        }
    }

    /* ---------------- ERROR HELPER ---------------- */
    private void LogError(string apiName, UnityWebRequest req)
    {
        Debug.LogError($"❌ {apiName} ERROR");
        Debug.LogError($"HTTP Status: {req.responseCode}");
        Debug.LogError(req.downloadHandler.text);
    }
}

[System.Serializable]
public class ApiResponseWrapper<T>
{
    public ApiResponse<T> apiResponse;
}

[System.Serializable]
public class ApiResponse<T>
{
    public T data;
    public string error;
    public bool success;
}

[System.Serializable]
public class CompanyData
{
    public int id;
    public string nome;
    public string sigla;
}

[System.Serializable]
public class CoinsData
{
    public int coinsCnpj3d;
    public bool contaConfirmada;
    public string dataCadastro;
    public string email;
    public int id;
    public string idCnpj3d;
    public string identificacao;
    public string nome;
    public string senha;
}
