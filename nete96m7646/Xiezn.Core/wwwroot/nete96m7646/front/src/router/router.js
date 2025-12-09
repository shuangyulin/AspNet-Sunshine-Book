import VueRouter from 'vue-router'
//引入组件
import Index from '../pages'
import Home from '../pages/home/home'
import Login from '../pages/login/login'
import Register from '../pages/register/register'
import Center from '../pages/center/center'
import Forum from '../pages/forum/list'
import ForumAdd from '../pages/forum/add'
import ForumDetail from '../pages/forum/detail'
import MyForumList from '../pages/forum/myForumList'
import Storeup from '../pages/storeup/list'
import AddrList from '../pages/shop-address/list'
import AddrAdd from '../pages/shop-address/addOrUpdate'
import Order from '../pages/shop-order/list'
import OrderConfirm from '../pages/shop-order/confirm'
import Cart from '../pages/shop-cart/list'
import News from '../pages/news/news-list'
import NewsDetail from '../pages/news/news-detail'
import payList from '../pages/pay'

import yonghuList from '../pages/yonghu/list'
import yonghuDetail from '../pages/yonghu/detail'
import yonghuAdd from '../pages/yonghu/add'
import shujifenleiList from '../pages/shujifenlei/list'
import shujifenleiDetail from '../pages/shujifenlei/detail'
import shujifenleiAdd from '../pages/shujifenlei/add'
import shujixinxiList from '../pages/shujixinxi/list'
import shujixinxiDetail from '../pages/shujixinxi/detail'
import shujixinxiAdd from '../pages/shujixinxi/add'
import shujixinxiChapter from '../pages/shujixinxi/chapter'
import zuopinxinxiList from '../pages/zuopinxinxi/list'
import zuopinxinxiDetail from '../pages/zuopinxinxi/detail'
import zuopinxinxiAdd from '../pages/zuopinxinxi/add'
import yangguangzhuanquList from '../pages/yangguangzhuanqu/list'
import yangguangzhuanquDetail from '../pages/yangguangzhuanqu/detail'
import yangguangzhuanquAdd from '../pages/yangguangzhuanqu/add'
import chatmessageList from '../pages/chatmessage/list'
import chatmessageDetail from '../pages/chatmessage/detail'
import chatmessageAdd from '../pages/chatmessage/add'
import friendList from '../pages/friend/list'
import friendDetail from '../pages/friend/detail'
import friendAdd from '../pages/friend/add'
import chathelperList from '../pages/chathelper/list'
import chathelperDetail from '../pages/chathelper/detail'
import chathelperAdd from '../pages/chathelper/add'
import forumtypeList from '../pages/forumtype/list'
import forumtypeDetail from '../pages/forumtype/detail'
import forumtypeAdd from '../pages/forumtype/add'
import forumreportList from '../pages/forumreport/list'
import forumreportDetail from '../pages/forumreport/detail'
import forumreportAdd from '../pages/forumreport/add'
import chargerecordList from '../pages/chargerecord/list'
import chargerecordDetail from '../pages/chargerecord/detail'
import chargerecordAdd from '../pages/chargerecord/add'
import newstypeList from '../pages/newstype/list'
import newstypeDetail from '../pages/newstype/detail'
import newstypeAdd from '../pages/newstype/add'
import sensitivewordsList from '../pages/sensitivewords/list'
import sensitivewordsDetail from '../pages/sensitivewords/detail'
import sensitivewordsAdd from '../pages/sensitivewords/add'
import discussshujixinxiList from '../pages/discussshujixinxi/list'
import discussshujixinxiDetail from '../pages/discussshujixinxi/detail'
import discussshujixinxiAdd from '../pages/discussshujixinxi/add'
import chaptershujixinxiList from '../pages/chaptershujixinxi/list'
import chaptershujixinxiDetail from '../pages/chaptershujixinxi/detail'
import chaptershujixinxiAdd from '../pages/chaptershujixinxi/add'
import bookmarkshujixinxiList from '../pages/bookmarkshujixinxi/list'
import bookmarkshujixinxiDetail from '../pages/bookmarkshujixinxi/detail'
import bookmarkshujixinxiAdd from '../pages/bookmarkshujixinxi/add'
import discusszuopinxinxiList from '../pages/discusszuopinxinxi/list'
import discusszuopinxinxiDetail from '../pages/discusszuopinxinxi/detail'
import discusszuopinxinxiAdd from '../pages/discusszuopinxinxi/add'
import discussyangguangzhuanquList from '../pages/discussyangguangzhuanqu/list'
import discussyangguangzhuanquDetail from '../pages/discussyangguangzhuanqu/detail'
import discussyangguangzhuanquAdd from '../pages/discussyangguangzhuanqu/add'

const originalPush = VueRouter.prototype.push
VueRouter.prototype.push = function push(location) {
	return originalPush.call(this, location).catch(err => err)
}

//配置路由
export default new VueRouter({
	routes:[
		{
      path: '/',
      redirect: '/index/home'
    },
		{
			path: '/index',
			component: Index,
			children:[
				{
					path: 'home',
					component: Home
				},
				{
					path: 'center',
					component: Center,
				},
				{
					path: 'pay',
					component: payList,
				},
				{
					path: 'forum',
					component: Forum
				},
				{
					path: 'forumAdd',
					component: ForumAdd
				},
				{
					path: 'forumDetail',
					component: ForumDetail
				},
				{
					path: 'myForumList',
					component: MyForumList
				},
				{
					path: 'storeup',
					component: Storeup
				},
                {
                    path: 'shop-address/list',
                    component: AddrList
                },
                {
                    path: 'shop-address/addOrUpdate',
                    component: AddrAdd
                },
				{
					path: 'shop-order/order',
					component: Order
				},
				{
					path: 'cart',
					component: Cart
				},
				{
					path: 'shop-order/orderConfirm',
					component: OrderConfirm
				},
				{
					path: 'news',
					component: News
				},
				{
					path: 'newsDetail',
					component: NewsDetail
				},
				{
					path: 'yonghu',
					component: yonghuList
				},
				{
					path: 'yonghuDetail',
					component: yonghuDetail
				},
				{
					path: 'yonghuAdd',
					component: yonghuAdd
				},
				{
					path: 'shujifenlei',
					component: shujifenleiList
				},
				{
					path: 'shujifenleiDetail',
					component: shujifenleiDetail
				},
				{
					path: 'shujifenleiAdd',
					component: shujifenleiAdd
				},
				{
					path: 'shujixinxi',
					component: shujixinxiList
				},
				{
					path: 'shujixinxiDetail',
					component: shujixinxiDetail
				},
				{
					path: 'shujixinxiAdd',
					component: shujixinxiAdd
				},
				{
					path: 'shujixinxiChapter',
					component: shujixinxiChapter
				},
				{
					path: 'zuopinxinxi',
					component: zuopinxinxiList
				},
				{
					path: 'zuopinxinxiDetail',
					component: zuopinxinxiDetail
				},
				{
					path: 'zuopinxinxiAdd',
					component: zuopinxinxiAdd
				},
				{
					path: 'yangguangzhuanqu',
					component: yangguangzhuanquList
				},
				{
					path: 'yangguangzhuanquDetail',
					component: yangguangzhuanquDetail
				},
				{
					path: 'yangguangzhuanquAdd',
					component: yangguangzhuanquAdd
				},
				{
					path: 'chatmessage',
					component: chatmessageList
				},
				{
					path: 'chatmessageDetail',
					component: chatmessageDetail
				},
				{
					path: 'chatmessageAdd',
					component: chatmessageAdd
				},
				{
					path: 'friend',
					component: friendList
				},
				{
					path: 'friendDetail',
					component: friendDetail
				},
				{
					path: 'friendAdd',
					component: friendAdd
				},
				{
					path: 'chathelper',
					component: chathelperList
				},
				{
					path: 'chathelperDetail',
					component: chathelperDetail
				},
				{
					path: 'chathelperAdd',
					component: chathelperAdd
				},
				{
					path: 'forumtype',
					component: forumtypeList
				},
				{
					path: 'forumtypeDetail',
					component: forumtypeDetail
				},
				{
					path: 'forumtypeAdd',
					component: forumtypeAdd
				},
				{
					path: 'forumreport',
					component: forumreportList
				},
				{
					path: 'forumreportDetail',
					component: forumreportDetail
				},
				{
					path: 'forumreportAdd',
					component: forumreportAdd
				},
				{
					path: 'chargerecord',
					component: chargerecordList
				},
				{
					path: 'chargerecordDetail',
					component: chargerecordDetail
				},
				{
					path: 'chargerecordAdd',
					component: chargerecordAdd
				},
				{
					path: 'newstype',
					component: newstypeList
				},
				{
					path: 'newstypeDetail',
					component: newstypeDetail
				},
				{
					path: 'newstypeAdd',
					component: newstypeAdd
				},
				{
					path: 'sensitivewords',
					component: sensitivewordsList
				},
				{
					path: 'sensitivewordsDetail',
					component: sensitivewordsDetail
				},
				{
					path: 'sensitivewordsAdd',
					component: sensitivewordsAdd
				},
				{
					path: 'discussshujixinxi',
					component: discussshujixinxiList
				},
				{
					path: 'discussshujixinxiDetail',
					component: discussshujixinxiDetail
				},
				{
					path: 'discussshujixinxiAdd',
					component: discussshujixinxiAdd
				},
				{
					path: 'chaptershujixinxi',
					component: chaptershujixinxiList
				},
				{
					path: 'chaptershujixinxiDetail',
					component: chaptershujixinxiDetail
				},
				{
					path: 'chaptershujixinxiAdd',
					component: chaptershujixinxiAdd
				},
				{
					path: 'bookmarkshujixinxi',
					component: bookmarkshujixinxiList
				},
				{
					path: 'bookmarkshujixinxiDetail',
					component: bookmarkshujixinxiDetail
				},
				{
					path: 'bookmarkshujixinxiAdd',
					component: bookmarkshujixinxiAdd
				},
				{
					path: 'discusszuopinxinxi',
					component: discusszuopinxinxiList
				},
				{
					path: 'discusszuopinxinxiDetail',
					component: discusszuopinxinxiDetail
				},
				{
					path: 'discusszuopinxinxiAdd',
					component: discusszuopinxinxiAdd
				},
				{
					path: 'discussyangguangzhuanqu',
					component: discussyangguangzhuanquList
				},
				{
					path: 'discussyangguangzhuanquDetail',
					component: discussyangguangzhuanquDetail
				},
				{
					path: 'discussyangguangzhuanquAdd',
					component: discussyangguangzhuanquAdd
				},
			]
		},
		{
			path: '/login',
			component: Login
		},
		{
			path: '/register',
			component: Register
		},
	]
})
