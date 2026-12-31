namespace VG.Utilites
{
	public abstract class EntityComponent : IEntityListener, IListener, IManagerListener
	{
		public Entity Entity { get; private set; }

		public void Init(Entity entity)
		{
			if (Entity == null)
			{
				Entity = entity;
			}
		}
	}
}
