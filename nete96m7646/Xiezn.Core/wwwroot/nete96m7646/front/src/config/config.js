export default {
	baseUrl: 'http://localhost:8080/nete96m7646/',
	name: '/nete96m7646',
	indexNav: [
		{
			name: '书籍信息',
			url: '/index/shujixinxi',
		},
		{
			name: '作品信息',
			url: '/index/zuopinxinxi',
		},
		{
			name: '阳光专区',
			url: '/index/yangguangzhuanqu',
		},
		{
			name: '社区论坛',
			url: '/index/forum'
		}, 
		{
			name: '通知公告',
			url: '/index/news'
		},
	],
	cateList: [
		{
			name: '书籍信息',
			refTable: 'shujifenlei',
			refColumn: 'shujifenlei',
		},
		{
			name: '作品信息',
			refTable: 'shujifenlei',
			refColumn: 'shujifenlei',
		},
		{
			name: '社区论坛',
			refTable: 'forumtype',
			refColumn: 'typename',
		},
		{
			name: '通知公告',
			refTable: 'newstype',
			refColumn: 'typename',
		},
	]
}
