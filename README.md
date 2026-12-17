# XamDataChart – マウスカーソル位置の座標を取得する方法

XamDataChart で、マウスカーソル位置の座標を取得するサンプルです。
`XamDataChart` の `CrosshairPoint` プロパティから、カーソル位置のワールド座標値 (0 から 1 の相対値) が得られます。これと `Series` を `MultiBinding` で `IMultiValueConverter` に渡して、軸上の座標値や、近くのデータ点を求めています。

詳しい解説は、KB 記事「[XamDataChart – マウスカーソル位置の座標を取得する方法](https://kb.jp.infragistics.com/?p=7745)」を参照してください。

## ポイント

- [MainWindow.xaml](KB7745_SampleApp1/MainWindow.xaml): `CrosshairPoint` の値と、2 つのコンバーターによる軸座標値、近傍データの表示を、`TextBlock` にバインドしています。
- [CrosshairPointToAxisCoordinate.cs](KB7745_SampleApp1/CrosshairPointToAxisCoordinate.cs): `CrosshairPoint` と Y 軸の最小値、最大値から、カーソル位置の Y 軸の値を計算します。
- [CrosshairPointToNearestDataPoint.cs](KB7745_SampleApp1/CrosshairPointToNearestDataPoint.cs): `Series.GetItem` で、`CrosshairPoint` の近くのデータ点を取得します。

## 実行方法

Visual Studio でソリューション `KB7745_SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WPF.Charts` 21.2.9 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。`dotnet build` でビルドできることを確認しています。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
