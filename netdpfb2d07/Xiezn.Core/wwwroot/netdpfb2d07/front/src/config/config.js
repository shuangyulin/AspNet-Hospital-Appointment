export default {
	baseUrl: 'http://localhost:8080/netdpfb2d07/',
	name: '/netdpfb2d07',
	indexNav: [
		{
			name: '科室信息',
			url: '/index/keshixinxi',
		},
		{
			name: '医院公告',
			url: '/index/news'
		},
	],
	cateList: [
		{
			name: '科室信息',
			refTable: 'keshifenlei',
			refColumn: 'keshifenlei',
		},
		{
			name: '医院公告',
			refTable: 'newstype',
			refColumn: 'typename',
		},
	]
}
