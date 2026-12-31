namespace VG.Utilites
{
	public abstract class EntityComponent<T> : EntityComponent where T : Entity
	{
		public new T Entity
		{
			get
			{
				Entity entity = ((EntityComponent)this).Entity;
				if ((object)entity != null)
				{
					return entity as T;
				}
				return null;
			}
		}
	}
}
