<template>
	<div>
		<div class="breadcrumb-preview">
			<el-breadcrumb :separator="'Ξ'">
				<el-breadcrumb-item class="item1" to="/"><a>首页</a></el-breadcrumb-item>
				<el-breadcrumb-item class="item2" v-for="(item, index) in breadcrumbItem" :key="index"><a>{{item.name}}</a></el-breadcrumb-item>
			</el-breadcrumb>
		</div>
	
		<div class="news-preview-pv">
			<el-form :inline="true" :model="formSearch" class="list-form-pv">
				<el-form-item class="search-item">
					<el-input v-model="title" placeholder="标题"></el-input>
				</el-form-item>
				<el-button class="search-btn" type="primary" @click="getNewsList(1)">
					<span class="icon iconfont icon-chakan14"></span>
					搜索
				</el-button>
			</el-form>
			
			<!-- category -->
			<div class="category-list">
				<div class="item" @click="categoryClick(0)" :class="categoryIndex == 0 ? 'active' : ''">全部</div>
				<div v-for="(item,index) in categoryList" @click="categoryClick(index+1)" :key="index" class="item" :class="categoryIndex == index+1 ? 'active' : ''">{{item.typename}}</div>
			</div>
			<div v-if="newsList.length" class="list8 index-pv1">
				<div class="list-body-top">
					<div class="list-item1" @click="toNewsDetail(newsList[0])">
						<img :src="baseUrl + newsList[0].picture">
						<div class="infoBox">
							<div class="name">{{newsList[0].title}}</div>
							<div class="desc">{{newsList[0].introduction}}</div>
							<div class="time">{{newsList[0].addtime.split(' ')[0]}}</div>
						</div>
					</div>
					<div class="list-body-right" v-if="newsList.length > 1">
						<div class="list-item" v-for="item,index in newsList" v-if="index > 0 && index < 5" @click="toNewsDetail(item)">
							<div class="time_item">
								<div class="day">{{item.addtime.split(" ")[0].split("-")[2]}}</div>
								<div class="year">{{item.addtime.split(" ")[0].split("-")[0] + '-' + item.addtime.split(" ")[0].split("-")[1]}}</div>
							</div>
							<div class="infoBox">
								<div class="name">{{item.title}}</div>
								<div class="desc">{{item.introduction}}</div>
								<span class="icon iconfont icon-jiantou37"></span>
							</div>
						</div>
					</div>
				</div>
				<div class="list-body" v-if="newsList.length > 4">
					<div class="list-item" v-for="item,index in newsList" v-if="index > 4" @click="toNewsDetail(item)">
						<div class="name">{{item.title}}</div>
						<div class="time">{{item.addtime.split(" ")[0]}}</div>
					</div>
				</div>
			</div>
		
			<el-pagination
				background
				id="pagination" class="pagination"
				:pager-count="7"
				:page-size="pageSize"
				:page-sizes="pageSizes"
				prev-text="<"
				next-text=">"
				:hide-on-single-page="true"
				:layout='["total","prev","pager","next","sizes","jumper"].join()'
				:total="total"
				@current-change="curChange"
				@prev-click="prevClick"
				@next-click="nextClick"
				></el-pagination>

			<!-- 热门信息 -->
			<div class="hot">
				<div class="hot-title">热门信息</div>
				<div class="hot-list">
					<div class="hot-item" v-for="item in hotList" :key="item.id" @click="toNewsDetail(item)">
						<img :src="baseUrl + item.picture" alt="">
						<div class="hot-name">{{ item.title }}</div>
						<div class="hot-time">{{item.addtime}}</div>
					</div>
				</div>
			</div>
			<!-- 最新动态 -->
			<div class="news">
				<div class="news-title">最新动态</div>
				<div class="news-list">
					<div class="news-item" v-for="item in recommendList" :key="item.id" @click="toNewsDetail(item)">
						<img :src="baseUrl + item.picture" alt="">
						<div class="news-name">{{ item.title }}</div>
						<div class="news-time">{{item.addtime}}</div>
					</div>
				</div>
			</div>
		</div>
	</div>
</template>

<script>
	export default {
		//数据集合
		data() {
			return {
				baseUrl: this.$config.baseUrl,
				breadcrumbItem: [
				  {
					name: '医院公告'
				  }
				],
				newsList: [],
				total: 1,
				pageSize: 10,
				pageSizes: [],
				totalPage: 1,
				layouts: '',
				title: '',
				categoryIndex: 0,
				categoryList: [],
				hotList: [],
				recommendList: [],
			}
		},
		created() {
			this.getCategoryList()
			
			this.getHotList()
			this.getRecommendList()
		},
		watch:{
			$route(newValue){
				this.getCategoryList()
			}
		},
		//方法集合
		methods: {
			getCategoryList(){
				this.$http.get('newstype/list', {}).then(res => {
					if (res.data.code == 0) {
						this.categoryList = res.data.data.list;
						if(this.$route.query.homeFenlei){
							for(let i=0;i<this.categoryList.length;i++) {
								if(this.$route.query.homeFenlei == this.categoryList[i].typename) {
									this.categoryIndex = i + 1;
									const currentRoute = this.$route;
									const routeWithoutQuery = { ...currentRoute };
									delete routeWithoutQuery.query;
									this.$router.replace(routeWithoutQuery)
									break;
								}
							}
						}
						this.getNewsList(1);
					}
				});
			},
			categoryClick(index) {
				this.categoryIndex = index
				this.getNewsList()
			},
			getNewsList(page) {
				let params = {page, limit: this.pageSize,sort:'addtime',order:'desc'};
				let searchWhere = {};
				if(this.title != '') searchWhere.title = '%' + this.title + '%';
				if(this.categoryIndex!=0){
					searchWhere.typename = this.categoryList[this.categoryIndex - 1].typename
				}
				this.$http.get('news/list', {params: Object.assign(params, searchWhere)}).then(res => {
					if (res.data.code == 0) {
						this.newsList = res.data.data.list;
						this.total = res.data.data.total;
						this.pageSize = Number(res.data.data.pageSize);
						this.totalPage = res.data.data.totalPage;
						if(this.pageSizes.length==0){
							this.pageSizes = [this.pageSize, this.pageSize*2, this.pageSize*3, this.pageSize*5];
						}
					}
				});
			},
			getHotList(){
				let params = {page:1, limit: 4,sort:'addtime',order:'desc'};
				this.$http.get('news/autoSort', {params: params}).then(res => {
					if (res.data.code == 0) {
						this.hotList = res.data.data.list;
					}
				});
			},
			getRecommendList(){
				let url = 'news/autoSort'
				if(localStorage.getItem('frontToken')){
					url = 'news/autoSort2'
				}
				let params = {page:1, limit: 4,sort:'addtime',order:'desc'};
				this.$http.get(url, {params: params}).then(res => {
					if (res.data.code == 0) {
						this.recommendList = res.data.data.list;
					}
				});
			},
			curChange(page) {
				this.getNewsList(page);
			},
			prevClick(page) {
				this.getNewsList(page);
			},
			nextClick(page) {
				this.getNewsList(page);
			},
			toNewsDetail(item) {
				this.$router.push({path: '/index/newsDetail', query: {id: item.id}});
			}
		}
	}
</script>

<style rel="stylesheet/scss" lang="scss" scoped>
	.news-preview-pv {
				margin: 10px auto;
				max-width: 1200px;
				background: none;
				width: 100%;
				position: relative;
				.list-form-pv {
						padding: 10px;
						background: none;
						display: flex;
						width: 100%;
						justify-content: center;
						align-items: center;
						flex-wrap: wrap;
						height: auto;
						.search-item {
								margin: 0 10px;
								.el-input {
										width: 100%;
									}
				.el-input /deep/ .el-input__inner {
										border: 1px solid #FE7715;
										border-radius: 8px;
										padding: 0 10px;
										margin: 0;
										outline: none;
										color: #56857A;
										width: 200px;
										font-size: 14px;
										line-height: 42px;
										height: 42px;
									}
			}
			.search-btn {
								cursor: pointer;
								border: 0;
								border-radius: 4px;
								padding: 0px 15px;
								margin: 0 10px 0 0;
								outline: none;
								color: #fff;
								background: #FE7715;
								width: auto;
								font-size: 14px;
								line-height: 42px;
								height: 42px;
								.icon {
										margin: 0 10px 0 0;
										color: #fff;
										font-size: 14px;
									}
			}
		}
		.category-list {
						border: none;
						border-radius: 0;
						padding: 10px 20px;
						background: #fff;
						display: flex;
						width: 100%;
						height: auto;
						.item {
								cursor: pointer;
								border-radius: 0 0 30px 30px;
								padding: 0 20px;
								margin: 0 10px 0 0;
								color: #fff;
								background: #FE7715;
								width: auto;
								font-size: 14px;
								line-height: 36px;
								text-align: center;
							}
			
			.item:hover {
								cursor: pointer;
								border-radius: 0 0 30px 30px;
								padding: 0 20px;
								margin: 0 10px 0 0;
								color: #fff;
								background: #000;
								width: auto;
								font-size: 14px;
								line-height: 36px;
								text-align: center;
							}
			
			.item.active {
								cursor: pointer;
								border-radius: 0 0 30px 30px;
								padding: 0 20px;
								margin: 0 10px 0 0;
								color: #fff;
								background: #000;
								width: auto;
								font-size: 14px;
								line-height: 36px;
								text-align: center;
							}
		}
		.list8 {
						padding: 10px;
						background: #fff;
						width: 100%;
						height: auto;
						.list-body-top {
								display: flex;
								width: 100%;
								height: auto;
								.list-item1 {
										width: 50%;
										position: relative;
										height: auto;
										img {
												object-fit: cover;
												display: block;
												width: 100%;
												height: 400px;
											}
					.infoBox {
												padding: 10px;
												z-index: 9;
												left: 0;
												bottom: 0;
												background: rgba(0,0,0,.3);
												width: 100%;
												position: absolute;
												.name {
														color: #fff;
														font-weight: 600;
														font-size: 16px;
														line-height: 24px;
													}
						.desc {
														max-height: 40px;
														overflow: hidden;
														color: #fff;
														font-size: 14px;
														line-height: 20px;
													}
						.time {
														color: #fff;
														font-size: 14px;
														line-height: 1.5;
													}
					}
				}
				.list-body-right {
										padding: 0 0 0 20px;
										width: 50%;
										height: auto;
										.list-item {
												padding: 5px 0;
												display: flex;
												width: 100%;
												justify-content: center;
												align-items: center;
												height: 100px;
												.time_item {
														border: 1px solid #efefef;
														padding: 10px 0;
														margin: 0 20px 0 0;
														flex-direction: column;
														display: flex;
														width: 80px;
														justify-content: center;
														align-items: center;
														height: 100%;
														.day {
																color: #333;
																font-size: 20px;
																line-height: 1.5;
															}
							.year {
																color: #333;
																font-size: 14px;
																line-height: 1.5;
															}
						}
						.infoBox {
														flex: 1;
														height: 100%;
														.name {
																color: #333;
																font-weight: 600;
																font-size: 16px;
																line-height: 24px;
															}
							.desc {
																max-height: 60px;
																overflow: hidden;
																color: #666;
																font-size: 14px;
																line-height: 20px;
															}
							.icon {
																color: #999;
																font-size: 14px;
																line-height: 20px;
																float: right;
															}
						}
					}
				}
			}
			.list-body {
								margin: 20px 0 0 0;
								width: 100%;
								height: auto;
								.list-item {
										padding: 0 10px;
										display: flex;
										width: 100%;
										border-color: #efefef;
										border-width: 0 0 1px;
										justify-content: space-between;
										border-style: solid;
										.name {
												color: #333;
												font-size: 16px;
												line-height: 40px;
											}
					.time {
												color: #999;
												font-size: 14px;
												line-height: 40px;
											}
				}
			}
		}
		.hot {
						margin: 30px 0 0;
						width: 100%;
						height: auto;
						.hot-title {
								padding: 0 0 0 160px;
								margin: 0 0 20px 0;
								color: #000;
								background: url(http://codegen.caihongy.cn/20250218/6f56b282a6f542ecae34f461011d6ea4.png) no-repeat left center;
								font-weight: 600;
								letter-spacing: 1px;
								width: 100%;
								font-size: 30px;
								line-height: 90px;
								text-align: left;
							}
			.hot-list {
								padding: 0;
								margin: 20px 0 0;
								background: none;
								display: flex;
								gap: 30px;
								width: 100%;
								height: auto;
								.hot-item {
										cursor: pointer;
										border-radius: 0;
										padding: 10px;
										background: #fff;
										width: 25%;
										border-color: #000;
										border-width: 0 0 5px 0;
										border-style: solid;
										height: auto;
										img {
												border: none;
												border-radius: 0;
												padding: 20px;
												margin: 0 auto;
												object-fit: cover;
												display: block;
												width: calc(100% - 30px);
												height: 200px;
											}
					.hot-name {
												padding: 0;
												color: #000000;
												font-size: 16px;
												line-height: 24px;
												text-align: center;
											}
					.hot-time {
												padding: 0 5px;
												color: #A7A7A7;
												font-size: 14px;
												line-height: 24px;
												text-align: center;
											}
				}
			}
		}
		.news {
						margin: 30px 0 0;
						width: 100%;
						height: auto;
						.news-title {
								padding: 0 0 0 160px;
								margin: 0 0 20px 0;
								color: #000;
								background: url(http://codegen.caihongy.cn/20250218/6f56b282a6f542ecae34f461011d6ea4.png) no-repeat left center;
								font-weight: 600;
								letter-spacing: 1px;
								width: 100%;
								font-size: 30px;
								line-height: 90px;
								text-align: left;
							}
			.news-list {
								padding: 0;
								margin: 20px 0 0;
								background: none;
								display: flex;
								gap: 30px;
								width: 100%;
								height: auto;
								.news-item {
										cursor: pointer;
										border-radius: 0;
										padding: 10px;
										background: #fff;
										width: 25%;
										border-color: #000;
										border-width: 0 0 5px 0;
										border-style: solid;
										height: auto;
										img {
												border: none;
												border-radius: 0;
												padding: 20px;
												margin: 0 auto;
												object-fit: cover;
												display: block;
												width: calc(100% - 30px);
												height: 200px;
											}
					.news-name {
												padding: 0;
												color: #000000;
												font-size: 16px;
												line-height: 24px;
												text-align: center;
											}
					.news-time {
												padding: 0 5px;
												color: #A7A7A7;
												font-size: 14px;
												line-height: 24px;
												text-align: center;
											}
				}
			}
		}
	}
	
	.index-pv1 .animation-box {
		transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, 0px, 0px);
		z-index: initial;
	}
	
	.index-pv1 .animation-box:hover {
				transform: rotate(0deg) scale(1) skew(0deg, 0deg) translate3d(0px, -10px, 0px);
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
</style>
