using Ionic.Zlib;
using System;
using System.IO;
public class GZipFileCompress
{
	public string m_fromFile;
	public string m_toFile;
	public int m_buffersize = 20480;
	protected int m_bytesRead;
	protected byte[] m_buffer;
	protected GZipStream m_gzStream;
	protected Stream m_fileFromStream;
	protected Stream m_fileToStream;
	protected bool m_nonStop;
	public bool IsDone
	{
		get;
		protected set;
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
	public GZipFileCompress(string fromFile, string toFile)
	{
		this.m_fromFile = fromFile;
		this.m_toFile = toFile;
		this.IsDone = false;
		this.BytesTotalToProcess = 0L;
		this.m_nonStop = false;
	}
	public GZipFileCompress(string fromFile, string toFile, int buffersize, bool nonStop)
	{
		this.m_fromFile = fromFile;
		this.m_toFile = toFile;
		this.m_buffersize = buffersize;
		this.IsDone = false;
		this.BytesTotalToProcess = 0L;
		this.m_nonStop = nonStop;
	}
	~GZipFileCompress()
	{
		this.DisposeStreams();
	}
	protected void DisposeStreams()
	{
		if (this.m_gzStream != null)
		{
			this.m_gzStream.Close();
			this.m_gzStream.Dispose();
		}
		if (this.m_fileToStream != null)
		{
			this.m_fileToStream.Close();
			this.m_fileToStream.Dispose();
		}
		if (this.m_fileFromStream != null)
		{
			this.m_fileFromStream.Close();
			this.m_fileFromStream.Dispose();
		}
		this.m_gzStream = null;
		this.m_fileToStream = null;
		this.m_fileFromStream = null;
	}
	public virtual void Start()
	{
		if (File.Exists(this.m_fromFile))
		{
			try
			{
				FileInfo fileInfo = new FileInfo(this.m_fromFile);
				this.BytesTotalToProcess = fileInfo.Length;
				this.m_buffer = new byte[this.m_buffersize];
				if (this.m_nonStop)
				{
					using (Stream stream = File.OpenRead(this.m_fromFile))
					{
						using (FileStream fileStream = File.Create(this.m_toFile))
						{
							using (Stream stream2 = new GZipStream(fileStream, CompressionMode.Compress, CompressionLevel.BestCompression))
							{
								int count;
								while ((count = stream.Read(this.m_buffer, 0, this.m_buffer.Length)) != 0)
								{
									stream2.Write(this.m_buffer, 0, count);
								}
								stream2.Close();
							}
							fileStream.Close();
						}
						stream.Close();
					}
				}
				else
				{
					this.m_fileFromStream = File.OpenRead(this.m_fromFile);
					this.m_fileToStream = File.Create(this.m_toFile);
					this.m_gzStream = new GZipStream(this.m_fileToStream, CompressionMode.Compress, CompressionLevel.BestCompression, true);
				}
			}
			catch (Exception)
			{
				this.IsDone = true;
				this.DisposeStreams();
			}
			return;
		}
		this.IsDone = true;
		this.DisposeStreams();
		throw new FileNotFoundException(this.m_fromFile);
	}
	public virtual void Update()
	{
		if (this.IsDone || this.m_nonStop)
		{
			return;
		}
		try
		{
			this.m_bytesRead = this.m_fileFromStream.Read(this.m_buffer, 0, this.m_buffer.Length);
			if (this.m_bytesRead > 0)
			{
				this.m_gzStream.Write(this.m_buffer, 0, this.m_bytesRead);
				this.BytesTotalProcessed += (long)this.m_bytesRead;
				if (this.BytesTotalToProcess > 0L)
				{
					this.Progress = (float)(this.BytesTotalProcessed / this.BytesTotalToProcess);
				}
				else
				{
					this.Progress = 0f;
				}
			}
			else
			{
				this.m_gzStream.Flush();
				this.m_fileToStream.Flush();
				this.DisposeStreams();
				this.IsDone = true;
			}
		}
		catch (Exception)
		{
			this.DisposeStreams();
			this.IsDone = true;
		}
	}
}
