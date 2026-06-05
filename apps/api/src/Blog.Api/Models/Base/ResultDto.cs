namespace Blog.Api.Models.Base
{
    /// <summary>
    /// 结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ResultDto<T> where T : class
    {
        /// 获取或设置状态码
        /// </summary>
        public int code { set; get; }
        /// <summary>
        /// 获取或设置消息内容
        /// </summary>
        public string msg { set; get; }
        /// <summary>
        /// 获取或设置对象
        /// </summary>
        public T data { set; get; }
    }
    /// <summary>
    /// 结果信息
    /// </summary>
    public class ResultDto
    {
        /// <summary>
        /// 成功结果信息
        /// </summary>
        /// <typeparam name="TEntity">返回结果类型</typeparam>
        /// <param name="model">返回对象</param>
        /// <returns>返回的对象</returns>
        public static ResultDto<string> Success()
        {
            return new ResultDto<string>() { code = 0, data = "" };
        }
        /// <summary>
        /// 成功结果信息
        /// </summary>
        /// <typeparam name="TEntity">返回结果类型</typeparam>
        /// <param name="model">返回对象</param>
        /// <returns>返回的对象</returns>
        public static ResultDto<TEntity> Success<TEntity>(TEntity model) where TEntity : class
        {
            return new ResultDto<TEntity>() { code = 0, data = model };
        }
        /// <summary>
        /// 错误信息
        /// </summary>
        /// <param name="code">状态码</param>
        /// <param name="msg">返回的信息</param>
        /// <returns>返回的对象</returns>
        public static ResultDto<string> Error(int code, string msg)
        {
            return new ResultDto<string>() { code = code, msg = msg };
        }
    }
}
