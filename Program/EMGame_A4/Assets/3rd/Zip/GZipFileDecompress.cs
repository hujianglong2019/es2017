using Ionic.Zlib;
using System;
using System.IO;
using UnityEngine;
public class GZipFileDecompress
{
	public int Buffersize = 20480;
	protected int bytesRead;
	protected byte[] buffer;
	protected GZipStream gzStream;
	protected Stream fileFromStream;
	protected Stream fileToStream;
	protected bool nonStop;
	public bool IsDone
	{
		get;
		protected set;
	}
	public bool IsFailed
	{
		get;
		private set;
	}
	public long BytesTotalToProcess
	{
		get;
		protected set;
	}
	public long BytesTotalProcessed
	{
		get;
		protected set;
	}
	public float Progress
	{
		get;
		protected set;
	}
	public string FromFile
	{
		get;
		set;
	}
	public string ToFile
	{
		get;
		set;
	}
	public GZipFileDecompress(string fromFile, string toFile)
	{
		this.FromFile = fromFile;
		this.ToFile = toFile;
		this.IsDone = false;
		this.BytesTotalToProcess = 0L;
		this.nonStop = false;
	}
	public GZipFileDecompress(string fromFile, string toFile, int buffersize, bool nonStop)
	{
		this.FromFile = fromFile;
		this.ToFile = toFile;
		this.Buffersize = buffersize;
		this.IsDone = false;
		this.BytesTotalToProcess = 0L;
		this.nonStop = nonStop;
	}
	~GZipFileDecompress()
	{
		this.DisposeStreams();
	}
	protected void DisposeStreams()
	{
		if (this.fileToStream != null)
		{
			this.fileToStream.Close();
			this.fileToStream.Dispose();
		}
		if (this.gzStream != null)
		{
			this.gzStream.Close();
			this.gzStream.Dispose();
		}
		if (this.fileFromStream != null)
		{
			this.fileFromStream.Close();
			this.fileFromStream.Dispose();
		}
		this.fileToStream = null;
		this.gzStream = null;
		this.fileFromStream = null;
	}
	public virtual void Start()
	{
		if (File.Exists(this.FromFile))
		{
			try
			{
				FileInfo fileInfo = new FileInfo(this.FromFile);
				this.BytesTotalToProcess = fileInfo.Length;
				this.buffer = new byte[this.Buffersize];
				if (this.nonStop)
				{
					using (Stream stream = File.OpenRead(this.FromFile))
					{
						using (Stream stream2 = new GZipStream(stream, CompressionMode.Decompress, false))
						{
							using (FileStream fileStream = File.Create(this.ToFile))
							{
								int count;
								while ((count = stream2.Read(this.buffer, 0, this.buffer.Length)) != 0)
								{
									fileStream.Write(this.buffer, 0, count);
								}
								this.Progress = 1f;
								this.IsDone = true;
								fileStream.Close();
							}
							stream2.Close();
						}
						stream.Close();
					}
				}
				else
				{
					this.fileFromStream = File.OpenRead(this.FromFile);
					this.gzStream = new GZipStream(this.fileFromStream, CompressionMode.Decompress, false);
					this.fileToStream = File.Create(this.ToFile);
				}
			}
			catch (Exception)
			{
				this.IsFailed = true;
				this.DisposeStreams();
				File.Delete(this.ToFile);
				this.IsDone = true;
				throw;
			}
			return;
		}
		this.IsDone = true;
		throw new FileNotFoundException(this.FromFile);
	}
	public virtual void Update()
	{
		if (this.IsDone || this.nonStop || this.IsFailed)
		{
			return;
		}
		try
		{
			this.bytesRead = this.gzStream.Read(this.buffer, 0, this.buffer.Length);
			if (this.bytesRead != 0)
			{
				this.fileToStream.Write(this.buffer, 0, this.bytesRead);
				this.BytesTotalProcessed += (long)this.bytesRead;
				if (this.BytesTotalToProcess > 0L)
				{
					this.Progress = (float)this.BytesTotalProcessed / (float)this.BytesTotalToProcess;
					this.Progress = Mathf.Min(this.Progress, 1f);
				}
				else
				{
					this.Progress = 0f;
				}
			}
			else
			{
				this.Progress = 1f;
				this.IsDone = true;
				this.DisposeStreams();
			}
		}
		catch (Exception)
		{
			this.IsFailed = true;
			this.DisposeStreams();
			File.Delete(this.ToFile);
			this.IsDone = true;
			throw;
		}
	}
}
