using UnityEngine;
using System.IO;
using Newtonsoft.Json;

/// <summary>
/// ステージデータをJSON形式で保存・読み込みするクラス(生クラス)
/// </summary>
public class JSONConverter
{
    StageDataBuilder    m_stageExporter;
    StageBlockManager   m_stageBlockManager;
    MStageBuilder       m_stageBuilder;
    MStageBlockCleaner  m_stageBlockCleaner;

    string path = Path.Combine(Application.dataPath, "StageData.json"); // JSONファイルの保存先パス

    public JSONConverter(MStageBuilder stageBuilder, MStageBlockCleaner stageBlockCleaner)
    {
        m_stageExporter     = new StageDataBuilder();
        m_stageBlockManager = new StageBlockManager();
        m_stageBuilder      = stageBuilder;
        m_stageBlockCleaner = stageBlockCleaner;
    }

    /// <summary>
    /// ステージのブロックデータをJSON形式に変換して保存するメソッド
    /// </summary>
    public void StageJSONConvert()
    {
        StageData data = m_stageExporter.Build(m_stageBlockManager.GetBlockTypeMap());
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    /// <summary>
    /// JSONファイルからステージデータを読み込み、ステージを再構築するメソッド
    /// </summary>
    /// <param name="dataPath">ステージデータのパス</param>
    public void StageJsonDeserialize(string dataPath)
    {
        if (File.Exists(path))
        {
            m_stageBlockCleaner.CleanStageObject();
            //string json = File.ReadAllText(dataPath);
            string json = File.ReadAllText(path);
            StageData data = JsonConvert.DeserializeObject<StageData>(json);
            m_stageBuilder.BuildStage(data);
        }
        else
        {
            Debug.LogError("StageData.jsonが見つかりません。");
        }
    }
}
