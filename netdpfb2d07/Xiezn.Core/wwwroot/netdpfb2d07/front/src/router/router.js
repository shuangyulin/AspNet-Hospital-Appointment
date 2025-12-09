import VueRouter from 'vue-router'
//引入组件
import Index from '../pages'
import Home from '../pages/home/home'
import Login from '../pages/login/login'
import Register from '../pages/register/register'
import Center from '../pages/center/center'
import Storeup from '../pages/storeup/list'
import News from '../pages/news/news-list'
import NewsDetail from '../pages/news/news-detail'
import payList from '../pages/pay'

import huanzheList from '../pages/huanzhe/list'
import huanzheDetail from '../pages/huanzhe/detail'
import huanzheAdd from '../pages/huanzhe/add'
import yishengList from '../pages/yisheng/list'
import yishengDetail from '../pages/yisheng/detail'
import yishengAdd from '../pages/yisheng/add'
import keshifenleiList from '../pages/keshifenlei/list'
import keshifenleiDetail from '../pages/keshifenlei/detail'
import keshifenleiAdd from '../pages/keshifenlei/add'
import keshixinxiList from '../pages/keshixinxi/list'
import keshixinxiDetail from '../pages/keshixinxi/detail'
import keshixinxiAdd from '../pages/keshixinxi/add'
import guahaoxinxiList from '../pages/guahaoxinxi/list'
import guahaoxinxiDetail from '../pages/guahaoxinxi/detail'
import guahaoxinxiAdd from '../pages/guahaoxinxi/add'
import quxiaoguahaoList from '../pages/quxiaoguahao/list'
import quxiaoguahaoDetail from '../pages/quxiaoguahao/detail'
import quxiaoguahaoAdd from '../pages/quxiaoguahao/add'
import jianchaxiangmuList from '../pages/jianchaxiangmu/list'
import jianchaxiangmuDetail from '../pages/jianchaxiangmu/detail'
import jianchaxiangmuAdd from '../pages/jianchaxiangmu/add'
import jianchayuyueList from '../pages/jianchayuyue/list'
import jianchayuyueDetail from '../pages/jianchayuyue/detail'
import jianchayuyueAdd from '../pages/jianchayuyue/add'
import jianchabaogaoList from '../pages/jianchabaogao/list'
import jianchabaogaoDetail from '../pages/jianchabaogao/detail'
import jianchabaogaoAdd from '../pages/jianchabaogao/add'
import binglixinxiList from '../pages/binglixinxi/list'
import binglixinxiDetail from '../pages/binglixinxi/detail'
import binglixinxiAdd from '../pages/binglixinxi/add'
import shoushuanpaiList from '../pages/shoushuanpai/list'
import shoushuanpaiDetail from '../pages/shoushuanpai/detail'
import shoushuanpaiAdd from '../pages/shoushuanpai/add'
import chatmessageList from '../pages/chatmessage/list'
import chatmessageDetail from '../pages/chatmessage/detail'
import chatmessageAdd from '../pages/chatmessage/add'
import friendList from '../pages/friend/list'
import friendDetail from '../pages/friend/detail'
import friendAdd from '../pages/friend/add'
import newstypeList from '../pages/newstype/list'
import newstypeDetail from '../pages/newstype/detail'
import newstypeAdd from '../pages/newstype/add'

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
					path: 'storeup',
					component: Storeup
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
					path: 'huanzhe',
					component: huanzheList
				},
				{
					path: 'huanzheDetail',
					component: huanzheDetail
				},
				{
					path: 'huanzheAdd',
					component: huanzheAdd
				},
				{
					path: 'yisheng',
					component: yishengList
				},
				{
					path: 'yishengDetail',
					component: yishengDetail
				},
				{
					path: 'yishengAdd',
					component: yishengAdd
				},
				{
					path: 'keshifenlei',
					component: keshifenleiList
				},
				{
					path: 'keshifenleiDetail',
					component: keshifenleiDetail
				},
				{
					path: 'keshifenleiAdd',
					component: keshifenleiAdd
				},
				{
					path: 'keshixinxi',
					component: keshixinxiList
				},
				{
					path: 'keshixinxiDetail',
					component: keshixinxiDetail
				},
				{
					path: 'keshixinxiAdd',
					component: keshixinxiAdd
				},
				{
					path: 'guahaoxinxi',
					component: guahaoxinxiList
				},
				{
					path: 'guahaoxinxiDetail',
					component: guahaoxinxiDetail
				},
				{
					path: 'guahaoxinxiAdd',
					component: guahaoxinxiAdd
				},
				{
					path: 'quxiaoguahao',
					component: quxiaoguahaoList
				},
				{
					path: 'quxiaoguahaoDetail',
					component: quxiaoguahaoDetail
				},
				{
					path: 'quxiaoguahaoAdd',
					component: quxiaoguahaoAdd
				},
				{
					path: 'jianchaxiangmu',
					component: jianchaxiangmuList
				},
				{
					path: 'jianchaxiangmuDetail',
					component: jianchaxiangmuDetail
				},
				{
					path: 'jianchaxiangmuAdd',
					component: jianchaxiangmuAdd
				},
				{
					path: 'jianchayuyue',
					component: jianchayuyueList
				},
				{
					path: 'jianchayuyueDetail',
					component: jianchayuyueDetail
				},
				{
					path: 'jianchayuyueAdd',
					component: jianchayuyueAdd
				},
				{
					path: 'jianchabaogao',
					component: jianchabaogaoList
				},
				{
					path: 'jianchabaogaoDetail',
					component: jianchabaogaoDetail
				},
				{
					path: 'jianchabaogaoAdd',
					component: jianchabaogaoAdd
				},
				{
					path: 'binglixinxi',
					component: binglixinxiList
				},
				{
					path: 'binglixinxiDetail',
					component: binglixinxiDetail
				},
				{
					path: 'binglixinxiAdd',
					component: binglixinxiAdd
				},
				{
					path: 'shoushuanpai',
					component: shoushuanpaiList
				},
				{
					path: 'shoushuanpaiDetail',
					component: shoushuanpaiDetail
				},
				{
					path: 'shoushuanpaiAdd',
					component: shoushuanpaiAdd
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
