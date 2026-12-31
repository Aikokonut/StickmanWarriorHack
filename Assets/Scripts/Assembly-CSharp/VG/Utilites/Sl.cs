using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace VG.Utilites
{
	public static class Sl
	{
		private static readonly Dictionary<string, SlLanguage> _languages;

		private static readonly List<SlItem> _items;

		[CompilerGenerated]
		private static Action<SlLanguage> m_LanguageChanged;

		public static SlLanguage BaseLanguage { get; private set; }

		public static SlLanguage CurrentLanguage { get; private set; }

		public static event Action<SlLanguage> LanguageChanged
		{
			[CompilerGenerated]
			add
			{
				Action<SlLanguage> action = Sl.m_LanguageChanged;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<SlLanguage> value2;
					if ((object)obj != null)
					{
						Action<SlLanguage> action2 = obj as Action<SlLanguage>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<SlLanguage> action3 = Interlocked.CompareExchange(ref Sl.m_LanguageChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<SlLanguage> action = Sl.m_LanguageChanged;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<SlLanguage> value2;
					if ((object)obj != null)
					{
						Action<SlLanguage> action2 = obj as Action<SlLanguage>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<SlLanguage> action3 = Interlocked.CompareExchange(ref Sl.m_LanguageChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public static void Init(SlLanguage baseLanguage)
		{
			if (BaseLanguage == null)
			{
				BaseLanguage = baseLanguage;
				AddLanguage(BaseLanguage);
				CurrentLanguage = BaseLanguage;
			}
		}

		public static void AddLanguage(SlLanguage language)
		{
			if (!_languages.ContainsKey(language.Id))
			{
				_languages.Add(language.Id, language);
			}
		}

		public static void ChangeLanguage()
		{
			List<SlLanguage> languages = GetLanguages();
			int num2 = languages.IndexOf(CurrentLanguage);
			SlLanguage language = languages[(languages.Count > num2 + 1) ? (num2 + 1) : 0];
			ChangeLanguage(language.Id);
		}

		public static void ChangeLanguage(string languageId)
		{
			if (CurrentLanguage.Id == languageId || !_languages.ContainsKey(languageId))
			{
				return;
			}
			CurrentLanguage = _languages[languageId];
			foreach (SlItem item in _items)
			{
				item.SetValue(item.LocalizationKey);
			}
			Sl.m_LanguageChanged?.Invoke(CurrentLanguage);
		}

		public static List<SlLanguage> GetLanguages()
		{
			List<SlLanguage> list = new List<SlLanguage>();
			foreach (SlLanguage language in _languages.Values)
			{
				list.Add(language);
			}
			return list;
		}

		public static bool IsLanguageExist(string languageId)
		{
			return _languages.ContainsKey(languageId);
		}

		public static string GetValue(string languageId, string key, SLTextCase textCase = SLTextCase.Original)
		{
			if (IsLanguageExist(languageId))
			{
				return _languages[languageId].GetValue(key, textCase);
			}
			Debug.LogWarning(languageId + " is not exist");
			return key;
		}

		public static string GetValue(string languageId, string key, int number, SLTextCase textCase = SLTextCase.Original)
		{
			if (IsLanguageExist(languageId))
			{
				return _languages[languageId].GetValue(key, number, textCase);
			}
			Debug.LogWarning(languageId + " is not exist");
			return key;
		}

		public static string GetValue(string key, SLTextCase textCase = SLTextCase.Original)
		{
			return CurrentLanguage.GetValue(key, textCase);
		}

		public static string GetValue(string key, int number, SLTextCase textCase = SLTextCase.Original)
		{
			return CurrentLanguage.GetValue(key, number, textCase);
		}

		internal static void AddItem(SlItem item)
		{
			if (!_items.Contains(item))
			{
				_items.Add(item);
			}
		}

		internal static void RemoveItem(SlItem item)
		{
			if (_items.Contains(item))
			{
				_items.Remove(item);
			}
		}

		static Sl()
		{
			Dictionary<string, SlLanguage> languages = new Dictionary<string, SlLanguage>();
			_languages = languages;
			List<SlItem> items = new List<SlItem>();
			_items = items;
			SlLanguage slLanguage = new SlLanguage("en", "English");
			SlLanguage slLanguage2 = new SlLanguage("ru", "Русский");
			SlLanguage slLanguage3 = new SlLanguage("es", "Español");
			slLanguage.SetValue("1 PLAYER", "1 PLAYER");
			slLanguage2.SetValue("1 PLAYER", "1 ИГРОК");
			slLanguage3.SetValue("1 PLAYER", "1 JUGADOR");
			slLanguage.SetValue("2 PLAYERS", "2 PLAYERS");
			slLanguage2.SetValue("2 PLAYERS", "2 ИГРОКА");
			slLanguage3.SetValue("2 PLAYERS", "2 JUGADORES");
			slLanguage.SetValue("OPTIONS", "OPTIONS");
			slLanguage2.SetValue("OPTIONS", "ОПЦИИ");
			slLanguage3.SetValue("OPTIONS", "OPCIONES");
			slLanguage.SetValue("BOOSTERS", "BOOSTERS");
			slLanguage2.SetValue("BOOSTERS", "БУСТЕРЫ");
			slLanguage3.SetValue("BOOSTERS", "POTENCIADORES");
			slLanguage.SetValue("EXIT", "EXIT");
			slLanguage2.SetValue("EXIT", "ВЫХОД");
			slLanguage3.SetValue("EXIT", "SALIDA");
			slLanguage.SetValue("START", "START");
			slLanguage2.SetValue("START", "СТАРТ");
			slLanguage3.SetValue("START", "EMPEZAR");
			slLanguage.SetValue("BACK", "BACK");
			slLanguage2.SetValue("BACK", "НАЗАД");
			slLanguage3.SetValue("BACK", "ATRÁS");
			slLanguage.SetValue("RESET", "RESET");
			slLanguage2.SetValue("RESET", "СБРОС");
			slLanguage3.SetValue("RESET", "RESTABLECER");
			slLanguage.SetValue("CANCEL", "CANCEL");
			slLanguage2.SetValue("CANCEL", "ОТМЕНА");
			slLanguage3.SetValue("CANCEL", "CANCELAR");
			slLanguage.SetValue("CONTINUE", "CONTINUE");
			slLanguage2.SetValue("CONTINUE", "ПРОДОЛЖИТЬ");
			slLanguage3.SetValue("CONTINUE", "CONTINUAR");
			slLanguage.SetValue("SELECT LEVEL", "SELECT LEVEL");
			slLanguage2.SetValue("SELECT LEVEL", "ВЫБРАТЬ УРОВЕНЬ");
			slLanguage3.SetValue("SELECT LEVEL", "SELECCIONAR NIVEL");
			slLanguage.SetValue("New levels will be soon", "New levels will be soon");
			slLanguage2.SetValue("New levels will be soon", "Новые уровни скоро будут");
			slLanguage3.SetValue("New levels will be soon", "Nuevos niveles serán añadidos");
			slLanguage.SetValue("level", "level");
			slLanguage2.SetValue("level", "уровень");
			slLanguage3.SetValue("level", "Nivel");
			slLanguage.SetValue("Best:", "Best:");
			slLanguage2.SetValue("Best:", "Лучший:");
			slLanguage3.SetValue("Best:", "Mejor:");
			slLanguage.SetValue("VERSUS", "VERSUS");
			slLanguage2.SetValue("VERSUS", "ДРУГ ПРОТИВ ДРУГА");
			slLanguage3.SetValue("VERSUS", "VERSUS");
			slLanguage.SetValue("ENDLESS MODE", "ENDLESS MODE");
			slLanguage2.SetValue("ENDLESS MODE", "БЕСКОНЕЧНЫЙ РЕЖИМ");
			slLanguage3.SetValue("ENDLESS MODE", "MODO SINFIN");
			slLanguage.SetValue("CAMPAIGN SELECT", "CAMPAIGN SELECT");
			slLanguage2.SetValue("CAMPAIGN SELECT", "ВЫБОР КАМПАНИИ");
			slLanguage3.SetValue("CAMPAIGN SELECT", "SELECCIONAR CAMPAÑA");
			slLanguage.SetValue("COOP CAMPAIGN SELECT", "COOP CAMPAIGN SELECT");
			slLanguage2.SetValue("COOP CAMPAIGN SELECT", "ВЫБОР КООП КАМПАНИИ");
			slLanguage3.SetValue("COOP CAMPAIGN SELECT", "SELECCIONAR CAMPAÑA COOPERATIVA");
			slLanguage.SetValue("LOCKED", "LOCKED");
			slLanguage2.SetValue("LOCKED", "ЗАКРЫТО");
			slLanguage3.SetValue("LOCKED", "BLOQUEADO");
			slLanguage.SetValue("UNLOCK", "UNLOCK");
			slLanguage2.SetValue("UNLOCK", "ОТКРЫТЬ");
			slLanguage3.SetValue("UNLOCK", "DESBLOQUEAR");
			slLanguage.SetValue("MAIN MENU", "MAIN MENU");
			slLanguage2.SetValue("MAIN MENU", "В МЕНЮ");
			slLanguage3.SetValue("MAIN MENU", "MENÚ PRINCIPAL");
			slLanguage.SetValue("TO LEVELS", "TO LEVELS");
			slLanguage2.SetValue("TO LEVELS", "К УРОВНЯМ");
			slLanguage3.SetValue("TO LEVELS", "IR A NIVELES");
			slLanguage.SetValue("NEXT LEVEL", "NEXT LEVEL");
			slLanguage2.SetValue("NEXT LEVEL", "СЛЕД.");
			slLanguage3.SetValue("NEXT LEVEL", "SIGUIENTE NIVEL");
			slLanguage.SetValue("RETRY", "RETRY");
			slLanguage2.SetValue("RETRY", "ЕЩЕ РАЗ");
			slLanguage3.SetValue("RETRY", "REINTENTAR");
			slLanguage.SetValue("REPLAY", "REPLAY");
			slLanguage2.SetValue("REPLAY", "ПОВТОР");
			slLanguage3.SetValue("REPLAY", "REPETIR");
			slLanguage.SetValue("PAUSE", "PAUSE");
			slLanguage2.SetValue("PAUSE", "ПАУЗА");
			slLanguage3.SetValue("PAUSE", "PAUSA");
			slLanguage.SetValue("RESUME", "RESUME");
			slLanguage2.SetValue("RESUME", "ПРОДОЛЖ.");
			slLanguage3.SetValue("RESUME", "REANUDAR");
			slLanguage.SetValue("RESTART", "RESTART");
			slLanguage2.SetValue("RESTART", "ЗАНОВО");
			slLanguage3.SetValue("RESTART", "REINICIAR");
			slLanguage.SetValue("Time:", "Time:");
			slLanguage2.SetValue("Time:", "Время:");
			slLanguage3.SetValue("Time:", "Tiempo:");
			slLanguage.SetValue("Kills:", "Kills:");
			slLanguage2.SetValue("Kills:", "Убито:");
			slLanguage3.SetValue("Kills:", "Asesinatos:");
			slLanguage.SetValue("KILLS", "KILLS");
			slLanguage2.SetValue("KILLS", "УБИТО");
			slLanguage3.SetValue("KILLS", "ASESINATOS");
			slLanguage.SetValue("Speed", "Speed");
			slLanguage2.SetValue("Speed", "Скорость");
			slLanguage3.SetValue("Speed", "Velocidad");
			slLanguage.SetValue("BoostersUnavailable", "Boosters are unavailable\nin this mode");
			slLanguage2.SetValue("BoostersUnavailable", "Бустеры не доступны\nв этом режиме");
			slLanguage3.SetValue("BoostersUnavailable", "Potenciadores no disponibles\nen este modo de juego");
			slLanguage.SetValue("OnlyOneBooster", "You can use only\none booster per fight");
			slLanguage2.SetValue("OnlyOneBooster", "Только один бустер можно\nиспользовать за бой");
			slLanguage3.SetValue("OnlyOneBooster", "Solo puedes usar\nun potenciador por pelea");
			slLanguage.SetValue("GameVS", "Player 1\nvs\nPlayer 2");
			slLanguage2.SetValue("GameVS", "Игрок 1\nпротив\nИгрока 2");
			slLanguage3.SetValue("GameVS", "Jugador 1\nvs\nJugador 2");
			slLanguage.SetValue("GameEndless", "ENDLESS\nMODE");
			slLanguage2.SetValue("GameEndless", "БЕСКОНЕЧНЫЙ\nРЕЖИМ");
			slLanguage3.SetValue("GameEndless", "MODO\nSINFIN");
			slLanguage.SetValue("GameGO!", "GO!");
			slLanguage2.SetValue("GameGO!", "ВПЕРЕД!");
			slLanguage3.SetValue("GameGO!", "VE!");
			slLanguage.SetValue("GameWIN!", "WIN!");
			slLanguage2.SetValue("GameWIN!", "ПОБЕДА!");
			slLanguage3.SetValue("GameWIN!", "VICTORIA!");
			slLanguage.SetValue("GameP1WINS!", "Player 1 WINS!");
			slLanguage2.SetValue("GameP1WINS!", "Игрок 1\nПОБЕДИЛ!");
			slLanguage3.SetValue("GameP1WINS!", "Jugador 1\nES VICTORIOSO!");
			slLanguage.SetValue("GameP2WINS!", "Player 2 WINS!");
			slLanguage2.SetValue("GameP2WINS!", "Игрок 2\nПОБЕДИЛ!");
			slLanguage3.SetValue("GameP2WINS!", "Jugador 2\nES VICTORIOSO!");
			slLanguage.SetValue("GameLOSE!", "LOSE!");
			slLanguage2.SetValue("GameLOSE!", "ПОРАЖЕНИЕ!");
			slLanguage3.SetValue("GameLOSE!", "DERROTA!");
			slLanguage.SetValue("GameDRAW!", "DRAW!");
			slLanguage2.SetValue("GameDRAW!", "НИЧЬЯ!");
			slLanguage3.SetValue("GameDRAW!", "EMPATE!");
			slLanguage.SetValue("GameCompleted!", "Completed!");
			slLanguage2.SetValue("GameCompleted!", "Завершен!");
			slLanguage3.SetValue("GameCompleted!", "Completado!");
			slLanguage.SetValue("GameNotCompleted!", "Not Completed!");
			slLanguage2.SetValue("GameNotCompleted!", "Не Завершен!");
			slLanguage3.SetValue("GameNotCompleted!", "No Completado!");
			slLanguage.SetValue("GameCampaignCompleted!", "CAMPAIGN\n{0}\nIS COMPLETED!");
			slLanguage2.SetValue("GameCampaignCompleted!", "КОМПАНИЯ\n{0}\nЗАВЕРШЕНА!");
			slLanguage3.SetValue("GameCampaignCompleted!", "CAMPAÑA\n{0}\nFUE COMPLETADA!");
			slLanguage.SetValue("Tutor", "Use joystick to move\nstickman's head");
			slLanguage2.SetValue("Tutor", "Используй джойстик для\nуправления головой стикмена");
			slLanguage3.SetValue("Tutor", "Usa el joystick para mover\nla cabeza del stickman");
			slLanguage.SetValue("DON'T SHOW AGAIN", "DON'T SHOW");
			slLanguage2.SetValue("DON'T SHOW AGAIN", "НЕ ПОКАЗЫВАТЬ");
			slLanguage3.SetValue("DON'T SHOW AGAIN", "NO MOSTRAR");
			slLanguage.SetValue("DAILY REWARD", "DAILY REWARD");
			slLanguage2.SetValue("DAILY REWARD", "ЕЖЕДНЕВНЫЙ ПРИЗ");
			slLanguage3.SetValue("DAILY REWARD", "RECOMPENSA DIARIA");
			slLanguage.SetValue("day", "day");
			slLanguage2.SetValue("day", "день");
			slLanguage3.SetValue("DAY", "día");
			slLanguage.SetValue("COLLECT", "COLLECT");
			slLanguage2.SetValue("COLLECT", "ЗАБРАТЬ");
			slLanguage3.SetValue("COLLECT", "RECOLECTAR");
			slLanguage.SetValue("Reset Options", "Reset Options");
			slLanguage2.SetValue("Reset Options", "Сброс Настроек");
			slLanguage3.SetValue("Reset Options", "Reiniciar Opciones");
			slLanguage.SetValue("ResetDesc", "Do you really want\nto reset all options\nto their defaults?");
			slLanguage2.SetValue("ResetDesc", "Хочешь сбросить\nвсе настройки\nпо умолчанию?");
			slLanguage3.SetValue("ResetDesc", "Estas seguro de querer\nreiniciar todas las\nopciones a sus valores iniciales");
			slLanguage.SetValue("Exit Game", "Exit Game");
			slLanguage2.SetValue("Exit Game", "Покинуть Игру");
			slLanguage3.SetValue("Exit Game", "Salir del Juego");
			slLanguage.SetValue("ExitDesc", "Do you really want\nto exit the game?");
			slLanguage2.SetValue("ExitDesc", "Хочешь покинуть игру?");
			slLanguage3.SetValue("ExitDesc", "Estas seguro de querer\nsalir del juego?");
			slLanguage.SetValue("Unlock Campaign", "Unlock Campaign");
			slLanguage2.SetValue("Unlock Campaign", "Открыть Кампанию");
			slLanguage3.SetValue("Unlock Campaign", "Desbloquear Campaña");
			slLanguage.SetValue("UnlockDesc", "Do you really want to buy \n{0} campaign?");
			slLanguage2.SetValue("UnlockDesc", "Хочешь купить\nкампанию {0}?");
			slLanguage3.SetValue("UnlockDesc", "Estas seguro de que quieres\ncomprar la {0} campaña?");
			slLanguage.SetValue("KillThemAll", "Kill all enemies");
			slLanguage2.SetValue("KillThemAll", "Убить всех врагов");
			slLanguage3.SetValue("KillThemAll", "Asesina todos los enemigos");
			slLanguage.SetValue("Kill", "Kill");
			slLanguage2.SetValue("Kill", "Убить");
			slLanguage3.SetValue("Kill", "Asesina");
			slLanguage.SetValue("Hold on", "Hold on");
			slLanguage2.SetValue("Hold on", "Продержаться");
			slLanguage3.SetValue("Hold on", "Resiste");
			slLanguage.SetValue("NoBoosters", "Don't use any booster");
			slLanguage2.SetValue("NoBoosters", "Без бустеров");
			slLanguage3.SetValue("NoBoosters", "No uses ningun potenciador");
			slLanguage.SetValue("HealthLeft", "% health left");
			slLanguage2.SetValue("HealthLeft", "% здоровья");
			slLanguage3.SetValue("HealthLeft", "% de salud restante");
			slLanguage.SetValue("Complete in", "Complete in");
			slLanguage2.SetValue("Complete in", "Завершить за");
			slLanguage3.SetValue("Complete in", "Completa en");
			slLanguage.SetValue("RandomCampaignTip", "Complete 1st campaign\nto unlock Random campaign");
			slLanguage2.SetValue("RandomCampaignTip", "Заверши 1ую кампанию\nчтобы открыть Случайную кампанию");
			slLanguage3.SetValue("RandomCampaignTip", "Completa la primera campaña\npara desbloquear Capaña Aleatoria");
			slLanguage.SetValue("Reward", "Earned <color=#FDD96D>{0}</color> coins");
			slLanguage2.SetValue("Reward", "Получено <color=#FDD96D>{0}</color> монет");
			slLanguage3.SetValue("Reward", "Obtuviste <color=#FDD96D>{0}</color> monedas");
			slLanguage.SetValue("QRCode", "Do you like STICKMAN WARRIORS?\nGet it from Google Play for FREE");
			slLanguage2.SetValue("QRCode", "Нравится STICKMAN WARRIORS?\nСкачай игру в Google Play БЕСПЛАТНО");
			slLanguage3.SetValue("QRCode", "Te gusta STICKMAN WARRIORS?\nObtenlo en Google Play GRATIS!");
			slLanguage.SetValue("PlayerData", "Played time: {0} min, Money: {1}, Exp: {2}");
			slLanguage2.SetValue("PlayerData", "Время игры: {0} мин, Деньги: {1}, Опыт: {2}");
			slLanguage3.SetValue("PlayerData", "Tiempo Jugado: {0} min, Dinero: {1}, Exp: {2}");
			slLanguage.SetValue("Cloud", "Cloud");
			slLanguage2.SetValue("Cloud", "Облако");
			slLanguage3.SetValue("Cloud", "Nube");
			slLanguage.SetValue("Device", "Device");
			slLanguage2.SetValue("Device", "Устройство");
			slLanguage3.SetValue("Device", "Dispositivo");
			slLanguage.SetValue("DCloudData", "Cloud data conflict!");
			slLanguage2.SetValue("DCloudData", "Конфликт облачных данных!");
			slLanguage3.SetValue("DCloudData", "Conflicto con datos en la nube!");
			slLanguage.SetValue("DCloudDataText", "Which data you want to use?\n\nCLOUD - {0}\n\nDEVICE - {1}");
			slLanguage2.SetValue("DCloudDataText", "Какие данные ты хочешь использовать?\n\nВ ОБЛАКЕ - {0}\n\nУСТРОЙСТВО - {1}");
			slLanguage3.SetValue("DCloudDataText", "Cuales datos quieres usar?\n\nNUBE - {0}\n\nDISPOSITIVO -{1}");
			slLanguage.SetValue("GooglePlayDialog", "Do you want to watch our games at Google Play?");
			slLanguage2.SetValue("GooglePlayDialog", "Хотите посмотреть наши игры в Google Play?");
			slLanguage3.SetValue("GooglePlayDialog", "Quieres ver nuestros otros juegos en Google Play?");
			slLanguage.SetValue("FBDialog", "Do you want to go to our Facebook group?");
			slLanguage2.SetValue("FBDialog", "Хотите перейти к нашей группе в Facebook?");
			slLanguage3.SetValue("FBDialog", "Quieres unirte a nuestro grupo de Facebook?");
			slLanguage.SetValue("VKDialog", "Do you want to go to our VK group?");
			slLanguage2.SetValue("VKDialog", "Хотите перейти к нашей группе в VK?");
			slLanguage3.SetValue("VKDialog", "Quieres unirte a nuestro grupo VK?");
			slLanguage.SetValue("RPG MODE", "RPG MODE");
			slLanguage2.SetValue("RPG MODE", "РЕЖИМ РПГ");
			slLanguage3.SetValue("RPG MODE", "MODO RPG");
			slLanguage.SetValue("NEW GAME", "NEW GAME");
			slLanguage2.SetValue("NEW GAME", "НОВАЯ ИГРА");
			slLanguage3.SetValue("NEW GAME", "NUEVA PARTIDA");
			slLanguage.SetValue("UPGRADE", "UPGRADE");
			slLanguage2.SetValue("UPGRADE", "ПРОКАЧКА");
			slLanguage3.SetValue("UPGRADE", "MEJORAR");
			slLanguage.SetValue("WEAPONS", "WEAPONS");
			slLanguage2.SetValue("WEAPONS", "ОРУЖИЕ");
			slLanguage3.SetValue("WEAPONS", "ARMAS");
			slLanguage.SetValue("CREATE STICKMAN", "CREATE HERO");
			slLanguage2.SetValue("CREATE STICKMAN", "СОЗДАНИЕ ГЕРОЯ");
			slLanguage3.SetValue("CREATE STICKMAN", "CREA TU HÉROE");
			slLanguage.SetValue("Head:", "Head:");
			slLanguage2.SetValue("Head:", "Голова:");
			slLanguage3.SetValue("Head:", "Cabeza:");
			slLanguage.SetValue("HeadColor:", "Head color:");
			slLanguage2.SetValue("HeadColor:", "Цвет головы:");
			slLanguage3.SetValue("HeadColor:", "Color de cabeza:");
			slLanguage.SetValue("BodyColor:", "Body color:");
			slLanguage2.SetValue("BodyColor:", "Цвет туловища:");
			slLanguage3.SetValue("BodyColor:", "Color de cuerpo:");
			slLanguage.SetValue("LegsColor:", "Legs color:");
			slLanguage2.SetValue("LegsColor:", "Цвет ног:");
			slLanguage3.SetValue("LegsColor:", "Color de piernas:");
			slLanguage.SetValue("Height:", "Height:");
			slLanguage2.SetValue("Height:", "Высота:");
			slLanguage3.SetValue("Height:", "Altura:");
			slLanguage.SetValue("Thickness:", "Thickness:");
			slLanguage2.SetValue("Thickness:", "Толщина:");
			slLanguage3.SetValue("Thickness:", "Grosor:");
			slLanguage.SetValue("Press stat for buy", "(Press parameter for buy)");
			slLanguage2.SetValue("Press stat for buy", "(Нажми на параметр для покупки)");
			slLanguage3.SetValue("Press stat for buy", "(Presiona el parámetro para comprarlo)");
			slLanguage.SetValue("Power:", "Power:");
			slLanguage2.SetValue("Power:", "Сила:");
			slLanguage3.SetValue("Power:", "Poder:");
			slLanguage.SetValue("Health:", "Health:");
			slLanguage2.SetValue("Health:", "Жизнь:");
			slLanguage3.SetValue("Health:", "Salud:");
			slLanguage.SetValue("Speed:", "Speed:");
			slLanguage2.SetValue("Speed:", "Скорость:");
			slLanguage3.SetValue("Speed:", "Velocidad:");
			slLanguage.SetValue("Crit:", "Crit. hit %:");
			slLanguage2.SetValue("Crit:", "Крит. удар %:");
			slLanguage3.SetValue("Crit:", "% Ataque Crítico");
			slLanguage.SetValue("Stunning:", "Stunning sec:");
			slLanguage2.SetValue("Stunning:", "Оглушение сек:");
			slLanguage3.SetValue("Stunning:", "Tiempo de Aturdimiento");
			slLanguage.SetValue("Start new game", "Start new game");
			slLanguage2.SetValue("Start new game", "Начать новую игру");
			slLanguage3.SetValue("Start new game", "Empezar partida nueva");
			slLanguage.SetValue("New game dialog", "All current progress will be lost!\nDo you want to start a new game?");
			slLanguage2.SetValue("New game dialog", "Весь текущий прогресс будет потерян!\nВы хотите начать новую игру?");
			slLanguage3.SetValue("New game dialog", "Todo el progreso actual será perdido!\nQuieres empezar una nueva partida?");
			slLanguage.SetValue("BUY", "BUY");
			slLanguage2.SetValue("BUY", "КУПИТЬ");
			slLanguage3.SetValue("BUY", "COMPRAR");
			slLanguage.SetValue("+LEVEL", "+LEVEL");
			slLanguage2.SetValue("+LEVEL", "+УРОВЕНЬ");
			slLanguage3.SetValue("+LEVEL", "+NIVEL");
			slLanguage.SetValue("Select", "Select");
			slLanguage2.SetValue("Select", "Выбрать");
			slLanguage3.SetValue("Select", "Seleccionar");
			slLanguage.SetValue("damage", "damage");
			slLanguage2.SetValue("damage", "урон");
			slLanguage3.SetValue("damage", "daño");
			slLanguage.SetValue("LEVEL SELECT", "LEVEL SELECT");
			slLanguage2.SetValue("LEVEL SELECT", "ВЫБОР УРОВНЯ");
			slLanguage3.SetValue("LEVEL SELECT", "SELECCIÓN DE NIVEL");
			slLanguage.SetValue("RPGLevelCompleted!", "{0}\nIS COMPLETED!");
			slLanguage2.SetValue("RPGLevelCompleted!", "{0}\nЗАВЕРШЕН!");
			slLanguage3.SetValue("RPGLevelCompleted!", "{0}\nFUE COMPLETADO!");
			slLanguage.SetValue("CRIT.", "CRIT.");
			slLanguage2.SetValue("CRIT.", "КРИТ.");
			slLanguage3.SetValue("CRIT.", "CRIT.");
			slLanguage.SetValue("RPGModeCompleted!", "RPG MODE\nIS COMPLETED!");
			slLanguage2.SetValue("RPGModeCompleted!", "РЕЖИМ РПГ\nЗАВЕРШЕН!");
			slLanguage3.SetValue("RPGModeCompleted!", "MODO RPG\nFUE COMPLETADO!");
			slLanguage.SetValue("BuyWeaponDesk", "Do you really want to buy \n{0}?");
			slLanguage2.SetValue("BuyWeaponDesk", "Хочешь купить\n{0}?");
			slLanguage3.SetValue("BuyWeaponDesk", "Estas seguro de querer comprar esto?");
			slLanguage.SetValue("UpgradeWeaponDesk", "Do you really want to level-up \n{0}?");
			slLanguage2.SetValue("UpgradeWeaponDesk", "Хочешь повысить уровень\n{0}?");
			slLanguage3.SetValue("UpgradeWeaponDesk", "Estas seguro de querer subir de nivel esto?");
			slLanguage.SetValue("off", "off");
			slLanguage2.SetValue("off", "выкл");
			slLanguage3.SetValue("off", "No");
			slLanguage.SetValue("on", "on");
			slLanguage2.SetValue("on", "вкл");
			slLanguage3.SetValue("on", "Si");
			slLanguage.SetValue("Gravity:", "Gravity:");
			slLanguage2.SetValue("Gravity:", "Гравитация:");
			slLanguage3.SetValue("Gravity:", "Gravedad:");
			slLanguage.SetValue("Hit Force:", "Hit Force:");
			slLanguage2.SetValue("Hit Force:", "Сила Отдачи:");
			slLanguage3.SetValue("Hit Force:", "Fuerza de Golpes:");
			slLanguage.SetValue("Slow Motion:", "Slow Motion:");
			slLanguage2.SetValue("Slow Motion:", "Слоумошн:");
			slLanguage3.SetValue("Slow Motion:", "Cámara Lenta:");
			slLanguage.SetValue("Flexibility:", "Flexibility:");
			slLanguage2.SetValue("Flexibility:", "Гибкость:");
			slLanguage3.SetValue("Flexibility:", "Flexibilidad:");
			slLanguage.SetValue("Particles:", "Blood:");
			slLanguage2.SetValue("Particles:", "Кровь:");
			slLanguage3.SetValue("Particles:", "Sangre:");
			slLanguage.SetValue("Sounds:", "Sounds:");
			slLanguage2.SetValue("Sounds:", "Звуки:");
			slLanguage3.SetValue("Sounds:", "Sonidos:");
			slLanguage.SetValue("Music:", "Music:");
			slLanguage2.SetValue("Music:", "Музыка:");
			slLanguage3.SetValue("Music:", "Música:");
			slLanguage.SetValue("Precise Physics:", "Precise Physics:");
			slLanguage2.SetValue("Precise Physics:", "Точная Физика:");
			slLanguage3.SetValue("Precise Physics:", "Física Precisa:");
			slLanguage.SetValue("Joystick Side:", "Joystick Side:");
			slLanguage2.SetValue("Joystick Side:", "Джойстик:");
			slLanguage3.SetValue("Joystick Side:", "Lado del Joystick:");
			slLanguage.SetValue("Left", "Left");
			slLanguage2.SetValue("Left", "Слева");
			slLanguage3.SetValue("Left", "Izquierda");
			slLanguage.SetValue("Right", "Right");
			slLanguage2.SetValue("Right", "Справа");
			slLanguage3.SetValue("Right", "Derecha");
			slLanguage.SetValue("Free", "Free");
			slLanguage2.SetValue("Free", "Свобод.");
			slLanguage3.SetValue("Free", "Libre");
			slLanguage.SetValue("Difficulty:", "Difficulty:");
			slLanguage2.SetValue("Difficulty:", "Сложность:");
			slLanguage3.SetValue("Difficulty:", "Dificultad:");
			slLanguage.SetValue("Easy", "Easy:");
			slLanguage2.SetValue("Easy", "Легко");
			slLanguage3.SetValue("Easy", "Fácil");
			slLanguage.SetValue("Medium", "Medium:");
			slLanguage2.SetValue("Medium", "Средне");
			slLanguage3.SetValue("Medium", "Intermedia");
			slLanguage.SetValue("Hard", "Hard");
			slLanguage2.SetValue("Hard", "Тяжело");
			slLanguage3.SetValue("Hard", "Difícil");
			slLanguage.SetValue("Stickman:", "Stickman:");
			slLanguage2.SetValue("Stickman:", "Стикмен:");
			slLanguage3.SetValue("Stickman:", "Stickman:");
			slLanguage.SetValue("Left Arm:", "Left Arm:");
			slLanguage2.SetValue("Left Arm:", "Левая Рука:");
			slLanguage3.SetValue("Left Arm:", "Brazo Izquierdo:");
			slLanguage.SetValue("Right Arm:", "Right Arm:");
			slLanguage2.SetValue("Right Arm:", "Правая Рука:");
			slLanguage3.SetValue("Right Arm:", "Brazo Derecho:");
			slLanguage.SetValue("P1 Stickman:", "P1 Stickman:");
			slLanguage2.SetValue("P1 Stickman:", "И1 Стикмен:");
			slLanguage3.SetValue("P1 Stickman:", "J1 Stickman:");
			slLanguage.SetValue("P2 Stickman:", "P2 Stickman:");
			slLanguage2.SetValue("P2 Stickman:", "И2 Стикмен:");
			slLanguage3.SetValue("P2 Stickman:", "J2 Stickman:");
			slLanguage.SetValue("P1 Left Arm:", "P1 Left Arm:");
			slLanguage2.SetValue("P1 Left Arm:", "И1 Лев. Рука:");
			slLanguage3.SetValue("P1 Left Arm:", "J1 Brazo Izquierdo");
			slLanguage.SetValue("P1 Right Arm:", "P1 Right Arm:");
			slLanguage2.SetValue("P1 Right Arm:", "И1 Прав. Рука:");
			slLanguage3.SetValue("P1 Right Arm:", "J1 Brazo Derecho:");
			slLanguage.SetValue("P2 Left Arm:", "P2 Left Arm:");
			slLanguage2.SetValue("P2 Left Arm:", "И2 Лев. Рука:");
			slLanguage3.SetValue("P2 Left Arm:", "J2 Brazo Izquierdo");
			slLanguage.SetValue("P2 Right Arm:", "P2 Right Arm:");
			slLanguage2.SetValue("P2 Right Arm:", "И2 Прав. Рука:");
			slLanguage3.SetValue("P2 Right Arm:", "J2 Brazo Derecho");
			slLanguage.SetValue("Simple", "Simple");
			slLanguage2.SetValue("Simple", "Простой");
			slLanguage3.SetValue("Simple", "Simple");
			slLanguage.SetValue("Ninja", "Ninja");
			slLanguage2.SetValue("Ninja", "Ниндзя");
			slLanguage3.SetValue("Ninja", "Ninja");
			slLanguage.SetValue("Cop", "Cop");
			slLanguage2.SetValue("Cop", "Коп");
			slLanguage3.SetValue("Cop", "Policía");
			slLanguage.SetValue("Viking", "Viking");
			slLanguage2.SetValue("Viking", "Викинг");
			slLanguage3.SetValue("Viking", "Vikingo");
			slLanguage.SetValue("None", "None");
			slLanguage2.SetValue("None", "Нет");
			slLanguage3.SetValue("None", "Nada");
			slLanguage.SetValue("Stick", "Stick");
			slLanguage2.SetValue("Stick", "Палка");
			slLanguage3.SetValue("Stick", "Palo");
			slLanguage.SetValue("DoubleStick", "Double Sticks");
			slLanguage2.SetValue("DoubleStick", "Двойные Палки");
			slLanguage3.SetValue("DoubleStick", "Dos Palos");
			slLanguage.SetValue("Sword", "Sword");
			slLanguage2.SetValue("Sword", "Меч");
			slLanguage3.SetValue("Sword", "Espada");
			slLanguage.SetValue("DoubleSword", "Double Swords");
			slLanguage2.SetValue("DoubleSword", "Двойные Мечи");
			slLanguage3.SetValue("DoubleSword", "Dos Espadas");
			slLanguage.SetValue("Baton", "Baton");
			slLanguage2.SetValue("Baton", "Дубинка");
			slLanguage3.SetValue("Baton", "Porra");
			slLanguage.SetValue("DoubleBaton", "Double Batons");
			slLanguage2.SetValue("DoubleBaton", "Двойные Дубинки");
			slLanguage3.SetValue("DoubleBaton", "Dos Porras");
			slLanguage.SetValue("Dagger", "Dagger");
			slLanguage2.SetValue("Dagger", "Кинжал");
			slLanguage3.SetValue("Dagger", "Daga");
			slLanguage.SetValue("DoubleDagger", "Double Daggers");
			slLanguage2.SetValue("DoubleDagger", "Двойные Кинжалы");
			slLanguage3.SetValue("Double Dagger", "Dos Dagas");
			slLanguage.SetValue("DeathTouch", "DeathTouch");
			slLanguage2.SetValue("DeathTouch", "Смерт. Жало");
			slLanguage3.SetValue("DeathTouch", "ToqueMortal");
			slLanguage.SetValue("DoubleDeathTouch", "Double DeathTouch");
			slLanguage2.SetValue("DoubleDeathTouch", "Двойное Смерт. Жало");
			slLanguage3.SetValue("DoubleDeathTouch", "Dos ToqueMortales");
			slLanguage.SetValue("Nunchuck", "Nunchuck");
			slLanguage2.SetValue("Nunchuck", "Нунчаки");
			slLanguage3.SetValue("Nunchuck", "Nunchuck");
			slLanguage.SetValue("DoubleNunchuck", "Double Nunchucks");
			slLanguage2.SetValue("DoubleNunchuck", "Двойные Нунчаки");
			slLanguage3.SetValue("DoubleNunchuck", "Dos Nunchucks");
			slLanguage.SetValue("Pistol", "Pistol");
			slLanguage2.SetValue("Pistol", "Пистолет");
			slLanguage3.SetValue("Pistol", "Pistola");
			slLanguage.SetValue("DoublePistol", "Double Pistols");
			slLanguage2.SetValue("DoublePistol", "Двойные Пистолеты");
			slLanguage3.SetValue("DoublePistol", "Dos Pistolas");
			slLanguage.SetValue("Axe", "Axe");
			slLanguage2.SetValue("Axe", "Топор");
			slLanguage3.SetValue("Axe", "Hacha");
			slLanguage.SetValue("DoubleAxe", "Double Axes");
			slLanguage2.SetValue("DoubleAxe", "Двойные Топоры");
			slLanguage3.SetValue("DoubleAxe", "Dos Hachas");
			slLanguage.SetValue("Hammer", "Hammer");
			slLanguage2.SetValue("Hammer", "Молот");
			slLanguage3.SetValue("Hammer", "Martillo");
			slLanguage.SetValue("DoubleHammer", "Double Hammers");
			slLanguage2.SetValue("DoubleHammer", "Двойные Молоты");
			slLanguage3.SetValue("DoubleHammer", "Dos Martillos");
			slLanguage.SetValue("Claws", "Claws");
			slLanguage2.SetValue("Claws", "Когти");
			slLanguage3.SetValue("Claws", "Garras");
			slLanguage.SetValue("DoubleClaws", "Double Claws");
			slLanguage2.SetValue("DoubleClaws", "Двойные Когти");
			slLanguage3.SetValue("DoubleClaws", "Dos Garras");
			slLanguage.SetValue("Arena:", "Arena:");
			slLanguage2.SetValue("Arena:", "Арена:");
			slLanguage3.SetValue("Arena:", "Arena:");
			slLanguage.SetValue("Origin", "Origin");
			slLanguage2.SetValue("Origin", "Простая");
			slLanguage3.SetValue("Origin", "Origen");
			slLanguage.SetValue("Spikes1", "Spikes 1");
			slLanguage2.SetValue("Spikes1", "Шипы 1");
			slLanguage3.SetValue("Spikes1", "Pinchos 1");
			slLanguage.SetValue("Spikes2", "Spikes 2");
			slLanguage2.SetValue("Spikes2", "Шипы 2");
			slLanguage3.SetValue("Spikes2", "Pinchos 2");
			slLanguage.SetValue("Spikes3", "Spikes 3");
			slLanguage2.SetValue("Spikes3", "Шипы 3");
			slLanguage3.SetValue("Spikes3", "Pinchos 3");
			slLanguage.SetValue("Spikes4", "Spikes 4");
			slLanguage2.SetValue("Spikes4", "Шипы 4");
			slLanguage3.SetValue("Spikes4", "Pinchos 4");
			slLanguage.SetValue("Box", "Box");
			slLanguage2.SetValue("Box", "Бокс");
			slLanguage3.SetValue("Box", "Cuadrilatero");
			slLanguage.SetValue("Rotating", "Rotating");
			slLanguage2.SetValue("Rotating", "Вращение");
			slLanguage3.SetValue("Rotating", "Rotacional");
			slLanguage.SetValue("Cost:", "Cost:");
			slLanguage2.SetValue("Cost:", "Цена:");
			slLanguage3.SetValue("Cost:", "Costo:");
			slLanguage.SetValue("Boosters Desc", "(Click on icon to buy)");
			slLanguage2.SetValue("Boosters Desc", "(Нажми на иконку для покупки)");
			slLanguage3.SetValue("Boosters Desc", "(Selecciona un ícono para comprarlo)");
			slLanguage.SetValue("Health Booster Desc", "Totaly restores health\nof the stickman");
			slLanguage2.SetValue("Health Booster Desc", "Полностью восполняет\nздоровье стикмена");
			slLanguage3.SetValue("Health Booster Desc", "Restaura totalmente\nla salud de tu Stickman");
			slLanguage.SetValue("Strength Booster Desc", "Increase stickman's\nstrength in 2 times");
			slLanguage2.SetValue("Strength Booster Desc", "Увеличивает силу\nстикмена в 2 раза");
			slLanguage3.SetValue("Strength Booster Desc", "Aumenta en 2 veces la\nfuerza de tu Stickman");
			slLanguage.SetValue("Kill Booster Desc", "Kills the enemy stickman");
			slLanguage2.SetValue("Kill Booster Desc", "Убивает вражеского\nстикмена");
			slLanguage3.SetValue("Kill Booster Desc", "Asesina directamente\nal Stickman enemigo");
			slLanguage.SetValue("Random", "Random");
			slLanguage2.SetValue("Random", "Случайная");
			slLanguage3.SetValue("Random", "Aleatoria");
			slLanguage.SetValue("Classic", "Classic");
			slLanguage2.SetValue("Classic", "Классическая");
			slLanguage3.SetValue("Classic", "Clásica");
			slLanguage.SetValue("Advanced", "Advanced");
			slLanguage2.SetValue("Advanced", "Продвинутая");
			slLanguage3.SetValue("Advanced", "Avanzada");
			slLanguage.SetValue("Path of Ninja", "Path of Ninja");
			slLanguage2.SetValue("Path of Ninja", "Путь Ниндзя");
			slLanguage3.SetValue("Path of Ninja", "Camino del Ninja");
			slLanguage.SetValue("Stick of Law", "Stick of Law");
			slLanguage2.SetValue("Stick of Law", "Палка Закона");
			slLanguage3.SetValue("Stick of Law", "Palo de la Ley");
			slLanguage.SetValue("Alive or Dead", "Alive or Dead");
			slLanguage2.SetValue("Alive or Dead", "Живым или мертвым");
			slLanguage3.SetValue("Alive or Dead", "Vivo o Muerto");
			slLanguage.SetValue("Path of Ninja 2", "Path of Ninja 2");
			slLanguage2.SetValue("Path of Ninja 2", "Путь Ниндзя 2");
			slLanguage3.SetValue("Path of Ninja 2", "Camino del Ninja 2");
			slLanguage.SetValue("Stick of Law 2", "Stick of Law 2");
			slLanguage2.SetValue("Stick of Law 2", "Палка Закона 2");
			slLanguage3.SetValue("Stick of Law 2", "Palo de la Ley 2");
			slLanguage.SetValue("Boxer", "Boxer");
			slLanguage2.SetValue("Boxer", "Боксер");
			slLanguage3.SetValue("Boxer", "Boxeo");
			slLanguage.SetValue("Deadly Spikes", "Deadly Spikes");
			slLanguage2.SetValue("Deadly Spikes", "Смертельные Шипы");
			slLanguage3.SetValue("Deadly Spikes", "Pinchos Mortales");
			slLanguage.SetValue("Giant", "Giant");
			slLanguage2.SetValue("Giant", "Великан");
			slLanguage3.SetValue("Giant", "Gigante");
			slLanguage.SetValue("Vikings", "Vikings");
			slLanguage2.SetValue("Vikings", "Викинги");
			slLanguage3.SetValue("Vikings", "Vikingos");
			slLanguage.SetValue("Coop Random", "Coop Random");
			slLanguage2.SetValue("Coop Random", "Кооп Случайная");
			slLanguage3.SetValue("Coop Random", "Cooperativa Aleatoria");
			slLanguage.SetValue("Coop Classic", "Coop Classic");
			slLanguage2.SetValue("Coop Classic", "Кооп Классическая");
			slLanguage3.SetValue("Coop Classic", "Cooperativa Clásica");
			slLanguage.SetValue("Coop Advanced", "Coop Advanced");
			slLanguage2.SetValue("Coop Advanced", "Кооп Продвинутая");
			slLanguage3.SetValue("Coop Advanced", "Cooperativa Avanzada");
			slLanguage.SetValue("Path of Ninjas", "Path of Ninjas");
			slLanguage2.SetValue("Path of Ninjas", "Путь Ниндзей");
			slLanguage3.SetValue("Path of Ninjas", "Camino de los Ninjas");
			slLanguage.SetValue("Sticks of Law", "Sticks of Law");
			slLanguage2.SetValue("Sticks of Law", "Палки Закона");
			slLanguage3.SetValue("Sticks of Law", "Palos de la Ley");
			slLanguage.SetValue("Alives or Deads", "Alives or Deads");
			slLanguage2.SetValue("Alives or Deads", "Живые или мертвые");
			slLanguage3.SetValue("Alives or Deads", "Vivos o Muertos");
			slLanguage.SetValue("Path of Ninjas 2", "Path of Ninjas 2");
			slLanguage2.SetValue("Path of Ninjas 2", "Путь Ниндзей 2");
			slLanguage3.SetValue("Path of Ninjas 2", "Camino de los Ninjas 2");
			slLanguage.SetValue("Sticks of Law 2", "Sticks of Law 2");
			slLanguage2.SetValue("Sticks of Law 2", "Палки Закона 2");
			slLanguage3.SetValue("Sticks of Law 2", "Palos de la Ley 2");
			slLanguage.SetValue("NEnemies", "enemies,enemy");
			slLanguage2.SetValue("NEnemies", "врагов,врага,врагов");
			slLanguage3.SetValue("NEnemies", "enemigos,enemigo");
			slLanguage.SetValue("NSeconds", "seconds,second");
			slLanguage2.SetValue("NSeconds", "сек");
			slLanguage3.SetValue("NSeconds", "segundos,segundo");
			Init(slLanguage);
			AddLanguage(slLanguage2);
			AddLanguage(slLanguage3);
		}
	}
}
