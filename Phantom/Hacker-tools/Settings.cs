namespace Phantom
{
    internal record Settings(List<HttpLoginerConfig> HttpLoginerConfigs, List<DictionaryAttackConfig> DictionaryAttackConfigs, List<BruteForceConfig> BruteForceConfigs, List<CrackResult> CrackResultConfigs);
}
