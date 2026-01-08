using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PipeCalcul.Data;
using PipeCalcul.Services;
using PipeCalcul.ViewModels;
using PipeCalcul.Views;

namespace PipeCalcul
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ServiceProvider? ServiceProvider { get; private set; }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 配置依赖注入
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            ServiceProvider = serviceCollection.BuildServiceProvider();

            // 初始化数据库
            var db = ServiceProvider.GetRequiredService<DatabaseContext>();
            await db.InitializeDatabaseAsync();

            // 检查是否需要初始化数据
            var hasData = await db.HasFlangesDataAsync();
            if (!hasData)
            {
                // 首次启动，初始化法兰数据
                var flangeService = ServiceProvider.GetRequiredService<IFlangeService>();
                try
                {
                    System.Windows.MessageBox.Show("正在初始化法兰标准数据...\n\n1. GB/T 9124.1-2019\n2. HG/T 20592\n3. SH/T 3406", "数据初始化");

                    // 导入 GB/T 9124.1-2019 数据
                    await FlangeDataInitializer.InitializeGB_T_9124_1_2019_DataAsync(flangeService);

                    // 导入 HG/T 20592 数据
                    await FlangeDataInitializerHG_SH.InitializeHG_T_20592_DataAsync(flangeService);

                    // 导入 SH/T 3406 数据
                    await FlangeDataInitializerHG_SH.InitializeSH_T_3406_DataAsync(flangeService);

                    System.Windows.MessageBox.Show("所有法兰标准数据初始化完成！\n\n已导入标准：\n- GB/T 9124.1-2019\n- HG/T 20592\n- SH/T 3406", "完成");
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"法兰数据初始化失败: {ex.Message}", "错误");
                }
            }

            // 显示主窗口
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // 注册数据层
            services.AddSingleton<DatabaseContext>();

            // 注册服务
            services.AddSingleton<IFlangeService, FlangeService>();
            services.AddSingleton<IPipeCalculationService, PipeCalculationService>();

            // 注册ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<FlangeQueryViewModel>();
            services.AddTransient<PipeCalculationViewModel>();
            services.AddTransient<TeeCalculationViewModel>();
            services.AddTransient<ReducerCalculationViewModel>();
            services.AddTransient<FlangeDetailViewModel>();

            // 注册Views（需要通过依赖注入创建）
            services.AddTransient<MainWindow>();
            services.AddTransient<FlangeQueryView>();
            services.AddTransient<PipeCalculationView>();
            services.AddTransient<TeeCalculationView>();
            services.AddTransient<ReducerCalculationView>();
        }
    }
}
