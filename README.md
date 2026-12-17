# UltraDataChart – ValueOverlay と Crosshair に注釈を表示する

UltraDataChart の `ValueOverlay` と `CrosshairLayer` に、軸の注釈 (値のラベル) を表示するサンプルです。
どちらも `IsAxisAnnotationEnabled` プロパティを `true` にすると、軸の上に注釈が表示されます。
このサンプルでは、縦棒グラフに Y 軸と X 軸それぞれの `ValueOverlay` と、クロスヘアを追加しています。

詳しい解説は、KB 記事「[UltraDataChart – ValueOverlay と Crosshair に注釈を表示する](https://kb.jp.infragistics.com/?p=1990)」を参照してください。

## ポイント

- [Form1.cs](UltraDataChart_AxisAnnotations_CS/Form1.cs): `Form1_Load` で `ColumnSeries`、Y 軸用と X 軸用の `ValueOverlay`、`CrosshairLayer` を作成し、`IsAxisAnnotationEnabled = true` を設定して `ultraDataChart1.Series` に追加しています。
- [ProductSales.cs](UltraDataChart_AxisAnnotations_CS/Models/ProductSales.cs): チャートのデータソースです。

## 実行方法

Visual Studio でソリューション `UltraDataChart_AxisAnnotations_CS.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 です。
Infragistics Windows Forms v19.2 のアセンブリ (`Infragistics4.*.v19.2`) への参照が必要です。サンプルには含まれていないため、該当する版の製品をインストールするか、参照を設定し直してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
