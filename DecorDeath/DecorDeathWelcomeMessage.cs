using System;
using System.Runtime.CompilerServices;
using ProcGen;

namespace DecorDeath
{

	internal static class DecorDeathWelcomeMessage
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000027FB File Offset: 0x000009FB
		public static string PlaceholderBody
		{
			get
			{
				if (!DecorDeathCustomSettings.HasGracePeriod())
				{
					return "A dizimação da nossa colônia causou uma falha na Cápsula de Impressão. Os Duplicantes que ela cria parecem ser excepcionalmente sensíveis à aparência do ambiente ao seu redor.\n\nTemo que os efeitos a longo prazo dessa característica possam ser desastrosos.\n\nO apocalipse acabou; é hora de tornar tudo belo novamente.";
				}
				return "The decimation of our colony has caused a malfunction in the Printing Pod. The Duplicants it creates seem to be exceptionally sensitive to the looks of their surroundings.\n\nThe motivation to establish a new home seems to give them some tolerance, but I fear that the long-term effects of this trait could be disastrous.\n\nThe apocalypse is over, time to make everything beautiful again.";
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000280F File Offset: 0x00000A0F
		public static bool ShouldOverrideDefaultMessage()
		{
			if (!DecorDeathCustomSettings.IsPoorDecorDisabled())
			{
				CustomGameSettings instance = CustomGameSettings.Instance;
				object obj;
				if (instance == null)
				{
					obj = null;
				}
				else
				{
					ClusterLayout currentClusterLayout = instance.GetCurrentClusterLayout();
					obj = ((currentClusterLayout != null) ? currentClusterLayout.welcomeMessage : null);
				}
				return obj == null;
			}
			return false;
		}
	}
}
