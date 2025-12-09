<template>
	<div class="home-preview">




		<!-- 新闻资讯 -->
		<div id="animate_newsnews" class="news animate__animated">
			<div class="news_title_box">
				<span class="news_title">医院公告</span>
				<span class="news_subhead">{{'news'.toUpperCase()}}</span>
			</div>
			<!-- 样式十 -->
			<div v-if="newsList.length" class="list list10 index-pv1">
				<div v-if="newsList.length>0" @click="toDetail('newsDetail', newsList[0])" class="list-item1 animation-box">
					<img :src="baseUrl + newsList[0].picture" alt="">
					<div class="name line1">{{newsList[0].title}}</div>
					<div class="desc line2">{{newsList[0].introduction}}</div>
					<div class="time_item">
						<span class="icon iconfont icon-shijian21"></span>
						<span class="label">发布时间：</span>
						<span class="text">{{newsList[0].addtime}}</span>
					</div>
					<div class="publisher_item">
						<span class="icon iconfont icon-geren16"></span>
						<span class="label">发布人：</span>
						<span class="text">{{newsList[0].name}}</span>
					</div>
					<div class="like_item">
						<span class="icon iconfont icon-zan10"></span>
						<span class="label">点赞数：</span>
						<span class="text">{{newsList[0].thumbsupnum}}</span>
					</div>
					<div class="collect_item">
						<span class="icon iconfont icon-shoucang10"></span>
						<span class="label">收藏量：</span>
						<span class="text">{{newsList[0].storeupnum}}</span>
					</div>
					<div class="view_item">
						<span class="icon iconfont icon-chakan9"></span>
						<span class="label">点击量：</span>
						<span class="text">{{newsList[0].clicknum}}</span>
					</div>
					<div class="new10-list-item-identification">新闻动态</div>
				</div>
				<div class="right_box" v-if="newsList.length>1">
					<div v-for="(item,index) in newsList" v-if="index<4 && index>0" :key="index" @click="toDetail('newsDetail', item)" class="list-item2 animation-box">
						<div class="name line1">{{ item.title }}</div>
						<div class="desc line2">{{ item.introduction }}</div>
						<div class="time_item">
							<span class="icon iconfont icon-shijian21"></span>
							<span class="label">发布时间：</span>
							<span class="text">{{item.addtime.split(' ')[0]}}</span>
						</div>
						<div class="publisher_item">
							<span class="icon iconfont icon-geren16"></span>
							<span class="label">发布人：</span>
							<span class="text">{{item.name}}</span>
						</div>
						<div class="like_item">
							<span class="icon iconfont icon-zan10"></span>
							<span class="label">点赞数：</span>
							<span class="text">{{item.thumbsupnum}}</span>
						</div>
						<div class="collect_item">
							<span class="icon iconfont icon-shoucang10"></span>
							<span class="label">收藏量：</span>
							<span class="text">{{item.storeupnum}}</span>
						</div>
						<div class="view_item">
							<span class="icon iconfont icon-chakan9"></span>
							<span class="label">点击量：</span>
							<span class="text">{{item.clicknum}}</span>
						</div>
						<div class="new10-list-item-identification">新闻动态</div>
					</div>
				</div>
			</div>
			<div class="moreBtn" @click="moreBtn('news')">
				<span class="text">查看更多</span>
				<i class="icon iconfont icon-gengduo1"></i>
			</div>
		</div>
		<!-- 新闻资讯 -->
		<!-- 特价商品 -->
		<div id="animate_listkeshixinxi" class="lists animate__animated">
			<div class="list_title_box">
				<span class="list_title">科室信息展示</span>
				<span class="list_subhead">{{'keshixinxi'.toUpperCase()}} SHOW</span>
			</div>
			<div v-if="keshixinxiList.length" class="list list11 index-pv1">
				<div class="tab_view">
					<template v-for="(item,index) in listList11keshixinxi">
						<div v-if="index < 6" class="tab" @click="listIndexClick11(item,'keshixinxi')">
							<span class="icon iconfont icon-jiantou34"></span>
							<img v-if="item.image" :src="baseUrl + (item.image?item.image.split(',')[0]:'')">
							<span class="text">{{item[listColumn11keshixinxi]}}</span>
						</div>
					</template>
					<div class="more_btn" @click="moreBtn('keshixinxi')">
						<span class="icon iconfont icon-jiantou34"></span>
						<div class="text">更多</div>
					</div>
				</div>
				<div class="list-body">
					<div class="item list-item animation-box" v-for="item,index in keshixinxiList" :key="index" @click="toDetail('keshixinxiDetail', item)">
						<img :name="item.id" v-if="preHttp(item.touxiang)" :src="item.touxiang.split(',')[0]" alt="" />
						<img :name="item.id" v-else :src="baseUrl + (item.touxiang?item.touxiang.split(',')[0]:'')" alt="" />
						<div class="name">{{item.keshimingcheng}}</div>
						<div class="name">{{item.keshifenlei}}</div>
						<div class="name">{{item.yishengxingming}}</div>
						<div class="name">职称:{{item.zhicheng}}</div>
					</div>
				</div>
			</div>
			<div class="moreBtn" @click="moreBtn('keshixinxi')">
				<span class="text">查看更多</span>
				<i class="icon iconfont icon-gengduo1"></i>
			</div>
	

		</div>
		<!-- 特价商品 -->
	</div>
</template>

<script>
import 'animate.css'
import Swiper from "swiper";

	export default {
		//数据集合
		data() {
			return {
				baseUrl: '',
				newsList: [],

				keshixinxiList: [],



				listIndex11keshixinxi: 0,
				listList11keshixinxi: [],
				listColumn11keshixinxi: '',

			}
		},
		created() {
			this.baseUrl = this.$config.baseUrl;
			this.getNewsList();
			this.getList();
			this.keshixinxiListCate()
		},
		mounted() {
			window.addEventListener('scroll', this.handleScroll)
			setTimeout(()=>{
				this.handleScroll()
			},100)
			
			this.swiperChanges()
		},
		beforeDestroy() {
			window.removeEventListener('scroll', this.handleScroll)
		},
		//方法集合
		methods: {
			swiperChanges() {
				setTimeout(()=>{
				},750)
			},

			keshixinxiListCate(){
				this.$http.get('keshifenlei/list',{}).then(res => {
					if (res.data.code == 0) {
						this.listList11keshixinxi = res.data.data.list
					}
				});
				this.listColumn11keshixinxi = 'keshifenlei'
			},
			listIndexClick11(index, name) {
				this['listIndex11' + name] = index[this['listColumn11' + name]]
				this.getList()
			},

			handleScroll() {
				let arr = [
					{id:'about',css:'animate__'},
					{id:'system',css:'animate__'},
					{id:'animate_listkeshixinxi',css:'animate__'},
					{id:'animate_newsnews',css:'animate__'},
				]
			
				for (let i in arr) {
					let doc = document.getElementById(arr[i].id)
					if (doc) {
						let top = doc.offsetTop
						let win_top = window.innerHeight + window.pageYOffset
						// console.log(top,win_top)
						if (win_top > top && doc.classList.value.indexOf(arr[i].css) < 0) {
							// console.log(doc)
							doc.classList.add(arr[i].css)
						}
					}
				}
			},
			preHttp(str) {
				return str && str.substr(0,4)=='http';
			},
			preHttp2(str) {
				return str && str.split(',w').length>1;
			},
			getNewsList() {
				let data = {
					page: 1,
					limit: 4,
					sort: 'addtime',
					order: 'desc'
				}
				this.$http.get('news/list', {params: data}).then(res => {
					if (res.data.code == 0) {
						this.newsList = res.data.data.list;
					
					}
				});
			},
			getList() {
				let autoSortUrl = "";
				let data = {}
			
				data = {
					page: 1,
					limit: 6,
				}
				if(this.listIndex11keshixinxi){
					data.keshifenlei = this.listIndex11keshixinxi
				}

				this.$http.get('keshixinxi/list', {params: data}).then(res => {
					if (res.data.code == 0) {
						this.keshixinxiList = res.data.data.list;
					}
				});
			},
			toDetail(path, item) {
				this.$router.push({path: '/index/' + path, query: {id: item.id}});
			},
			moreBtn(path) {
				this.$router.push({path: '/index/' + path});
			}
		}
	}
</script>

<style rel="stylesheet/scss" lang="scss" scoped>
	.home-preview {
		padding: 0;
		margin: 0 auto;
		flex-direction: column;
		display: flex;
		width: 100%;
		.news {
			padding: 30px calc(50% - 600px);
			margin: 0;
			overflow: hidden;
			background: #F0EBE7;
			width: 100%;
			position: relative;
			order: 4;
			height: auto;
			.news_title_box {
				padding: 0 0 0 160px;
				margin: 0 0 20px 0;
				color: #000;
				background: url(http://codegen.caihongy.cn/20250218/0241ede6a7fd43a9a34776f3eea3a0e0.png) no-repeat left center;
				font-weight: 600;
				letter-spacing: 1px;
				width: 100%;
				font-size: 30px;
				line-height: 90px;
				text-align: left;
				.news_title {
					color: inherit;
					font-weight: 600;
					font-size: inherit;
				}
				.news_subhead {
					margin: 0 0 10px;
					color: #999;
					display: none;
					width: 100%;
					font-size: 20px;
					line-height: 1.5;
					text-align: center;
				}
			}
			.index-pv1 .animation-box:hover {
				transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, 10px, 0px);
				-webkit-perspective: 1000px;
				perspective: 1000px;
				transition: 0.3s;
				z-index: 1;
			}
			.index-pv1 .animation-box img:hover {
				transform: rotate(0deg) scale(1.1) skew(0deg, 0deg) translate3d(0px, 0px, 0px);
				-webkit-perspective: 1000px;
				perspective: 1000px;
				transition: 0.3s;
			}
			.list10 {
				padding: 0;
				margin: 30px 0 0;
				background: none;
				display: flex;
				width: 100%;
				height: auto;
				.list-item1 {
					border-radius: 10px;
					margin: 0 40px 0 0;
					overflow: hidden;
					background: #343434;
					flex: auto;
					width: 0;
					position: relative;
					height: auto;
					img {
						object-fit: cover;
						display: block;
						width: 100%;
						height: 300px;
					}
					.name {
						padding: 0 10px;
						color: #fff;
						font-size: 16px;
						line-height: 24px;
					}
					.desc {
						padding: 0 10px;
						max-height: 72px;
						overflow: hidden;
						color: #FFFFFF;
						font-size: 14px;
						line-height: 24px;
					}
					.time_item {
						padding: 0 10px;
						color: #5BD6A7;
						.icon {
							margin: 0 2px 0 0;
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.label {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.text {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
					}
					.publisher_item {
						padding: 0 10px;
						color: #FE7715;
						display: inline-block;
						.icon {
							margin: 0 2px 0 0;
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.label {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.text {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
					}
					.like_item {
						padding: 0 10px;
						color: #FE7715;
						display: inline-block;
						.icon {
							margin: 0 2px 0 0;
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.label {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.text {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
					}
					.collect_item {
						padding: 0 10px;
						color: #FE7715;
						display: inline-block;
						.icon {
							margin: 0 2px 0 0;
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.label {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.text {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
					}
					.view_item {
						padding: 0 10px;
						color: #FE7715;
						display: inline-block;
						.icon {
							margin: 0 2px 0 0;
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.label {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
						.text {
							color: inherit;
							font-size: 12px;
							line-height: 1.5;
						}
					}
					.new10-list-item-identification {
						cursor: pointer;
						padding: 0 10px;
						margin: 0 10px 10px;
						color: #FE7715;
						background: #fff;
						display: inline-block;
						font-size: 12px;
						line-height: 24px;
					}
				}
				.right_box {
					border-radius: 10px;
					padding: 10px;
					margin: 0;
					overflow: hidden;
					flex-direction: column;
					background: #fff;
					display: flex;
					gap: 20px;
					width: 540px;
					justify-content: space-between;
					position: relative;
					height: auto;
					.list-item2 {
						padding: 0 0 10px 0 ;
						background: none;
						width: 100%;
						border-color: #FE7715;
						border-width: 0 0 2px 0;
						position: relative;
						border-style: solid;
						height: auto;
						.name {
							padding: 0;
							color: #000;
							font-size: 16px;
							line-height: 24px;
						}
						.desc {
							padding: 0;
							max-height: 72px;
							overflow: hidden;
							color: #666;
							font-size: 14px;
							line-height: 24px;
						}
						.time_item {
							padding: 0;
							color: #5BD6A7;
							.icon {
								margin: 0 2px 0 0;
								color: inherit;
								font-size: 12px;
								line-height: 1.5;
							}
							.label {
								color: inherit;
								font-size: 12px;
								line-height: 1.5;
							}
							.text {
								color: inherit;
								font-size: 12px;
								line-height: 1.5;
							}
						}
						.publisher_item {
							padding: 0 10px 0 0;
							display: inline-block;
							.icon {
								margin: 0 2px 0 0;
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.label {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.text {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
						}
						.like_item {
							padding: 0 10px 0 0;
							display: inline-block;
							.icon {
								margin: 0 2px 0 0;
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.label {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.text {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
						}
						.collect_item {
							padding: 0 10px 0 0;
							display: inline-block;
							.icon {
								margin: 0 2px 0 0;
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.label {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.text {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
						}
						.view_item {
							padding: 0 10px 0 0;
							display: inline-block;
							.icon {
								margin: 0 2px 0 0;
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.label {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
							.text {
								color: #666;
								font-size: 12px;
								line-height: 1.5;
							}
						}
						.new10-list-item-identification {
							padding: 0 10px;
							color: #fff;
							background: #FE7715;
							display: inline-block;
							font-size: 12px;
							line-height: 24px;
						}
					}
				}
			}
			.moreBtn {
				border: 0;
				cursor: pointer;
				margin: 0;
				color: #fff;
				display: block;
				font-size: 16px;
				line-height: 90px;
				right: calc(50% - 600px);
				top: 30px;
				background: url(http://codegen.caihongy.cn/20250218/6776b84583464a228cf5f0a3641b2909.png) ;
				width: 255px;
				position: absolute;
				text-align: center;
				height: 90px;
				.text {
					color: inherit;
					font-size: inherit;
				}
				.icon {
					color: inherit;
					font-size: inherit;
				}
			}
		}
		.lists {
			padding: 30px calc(50% - 600px) 60px;
			margin: 0 auto;
			background: url(http://codegen.caihongy.cn/20250218/5e238c82713a4d1385bd258682f8bb81.png) no-repeat bottom center ;
			width: 100%;
			position: relative;
			order: 3;
			height: auto;
			.list_title_box {
				padding: 0 0 0 160px;
				margin: 0 0 20px 0;
				color: #000;
				background: url(http://codegen.caihongy.cn/20250218/0241ede6a7fd43a9a34776f3eea3a0e0.png) no-repeat left center;
				font-weight: 600;
				letter-spacing: 1px;
				width: 100%;
				font-size: 30px;
				line-height: 90px;
				text-align: left;
				.list_title {
					color: inherit;
					font-weight: 600;
					font-size: inherit;
				}
				.list_subhead {
					margin: 0 0 10px;
					color: #999;
					display: none;
					width: 100%;
					font-size: 20px;
					line-height: 1.5;
					text-align: center;
				}
			}
			.index-pv1 .animation-box {
				transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, 0px, 0px);
				z-index: initial;
			}
			
			.index-pv1 .animation-box:hover {
				transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, 0px, 0px);
				-webkit-perspective: 1000px;
				perspective: 1000px;
				transition: 0.3s;
				z-index: 1;
			}
			
			.index-pv1 .animation-box img {
				transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, 0px, 0px);
			}
			
			.index-pv1 .animation-box img:hover {
				transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, 0px, 0px);
				-webkit-perspective: 1000px;
				perspective: 1000px;
				transition: 0.3s;
			}
			.list11 {
				padding: 0;
				margin: 20px 0 0;
				background: none;
				display: flex;
				width: 100%;
				justify-content: space-between;
				height: auto;
				.tab_view {
					margin: 0 20px 0 0;
					flex-direction: column;
					flex: none;
					background: #fff;
					display: flex;
					width: 160px;
					height: auto;
					.tab {
						cursor: pointer;
						padding: 0 20px;
						margin: 0;
						width: 100%;
						border-color: #efefef;
						border-width: 0 0 1px 0;
						border-style: solid;
						height: auto;
						.icon {
							margin: 0 5px 0 0;
							color: #333;
							font-size: 16px;
							line-height: 44px;
						}
						img {
							margin: 0 5px 0 0;
							object-fit: cover;
							display: inline-block;
							width: 44px;
							height: 44px;
						}
						.text {
							color: #333;
							font-size: 16px;
							line-height: 44px;
						}
					}
					.more_btn {
						cursor: pointer;
						padding: 0 20px;
						margin: 0;
						width: 100%;
						border-color: #efefef;
						border-width: 0 0 1px 0;
						border-style: solid;
						height: auto;
						.icon {
							margin: 0 5px 0 0;
							color: #333;
							font-size: 16px;
							line-height: 44px;
						}
						.text {
							color: #333;
							display: inline-block;
							font-size: 16px;
							line-height: 44px;
						}
					}
				}
				.list-body {
					flex: 1;
					background: none;
					display: flex;
					gap: 20px 0;
					justify-content: space-between;
					flex-wrap: wrap;
					height: auto;
					.list-item {
						padding: 10px;
						background: #fff;
						width: 31%;
						position: relative;
						height: auto;
						img {
							object-fit: cover;
							display: block;
							width: 100%;
							height: 200px;
						}
						.name {
							padding: 0;
							color: #333;
							font-size: 16px;
							line-height: 24px;
						}
						.price {
							padding: 0;
							color: #f00;
							font-size: 14px;
							line-height: 1.5;
						}
					}
				}
			}
			.moreBtn {
				border: 0;
				cursor: pointer;
				margin: 0;
				color: #fff;
				display: block;
				font-size: 16px;
				line-height: 90px;
				right: calc(50% - 600px);
				top: 30px;
				background: url(http://codegen.caihongy.cn/20250218/6776b84583464a228cf5f0a3641b2909.png) ;
				width: 255px;
				position: absolute;
				text-align: center;
				height: 90px;
				.text {
					color: inherit;
					font-size: inherit;
				}
				.icon {
					color: inherit;
					font-size: inherit;
				}
			}
		}
	}
</style>
